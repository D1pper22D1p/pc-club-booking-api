using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using PcClubBooking.Application.Bookings;
using PcClubBooking.Domain.Entities;
using PcClubBooking.Domain.Enums;
using PcClubBooking.Domain.Exceptions;
using PcClubBooking.Infrastructure.Data;

namespace PcClubBooking.Tests;

public class BookingServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public BookingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        _context = new AppDbContext(options);
        _bookingService = new BookingService(_context);
    }

    [Fact]
    public async Task CreatebookingAsync_WhenValidRequest_ShouldCreateBookingAndDeductBalance()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "gamer@test.ru", Balance = 1000m };
        var computer = new Computer { Id = Guid.NewGuid(), Number = 1, Zone = ComputerZone.Vip, HourlyRate = 300m, IsActive = true };
        _context.Users.Add(user);
        _context.Computers.Add(computer);
        await _context.SaveChangesAsync();

        var start = DateTime.UtcNow.AddHours(2);
        var end = start.AddHours(2);
        var request = new CreateBookingRequest(computer.Id, start, end);

        var result = await _bookingService.CreateBookingAsync(user.Id, request);

        result.Should().NotBeNull();
        result.TotalPrice.Should().Be(600m);
        result.Status.Should().Be(BookingStatus.Active);

        var updateUser = await _context.Users.FindAsync(user.Id);
        updateUser!.Balance.Should().Be(400m);
    }

    [Fact]
    public async Task CreateBookingAsync_WhenInsufficientFunds_ShouldThrowBusinessRuleException()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "broke@test.ru", Balance = 100m};
        var computer = new Computer { Id = Guid.NewGuid(), Number = 2, Zone = ComputerZone.Standard, HourlyRate = 200m, IsActive = true };
        _context.Users.Add(user);
        _context.Computers.Add(computer);
        await _context.SaveChangesAsync();

        var start = DateTime.UtcNow.AddHours(1);
        var end = start.AddHours(2);
        var request = new CreateBookingRequest(computer.Id, start, end);

        var act = async () => await _bookingService.CreateBookingAsync(user.Id, request);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*Недостаточно средств*");
    }

    [Fact]
    public async Task CreateBookingAsync_WhenTimeOverLaps_ShouldThrowBusinessRuleException()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "gamer@test.ru", Balance = 2000m };
        var computer = new Computer { Id = Guid.NewGuid(), Number = 3, Zone = ComputerZone.Bootcamp, HourlyRate = 250m, IsActive = true };
        _context.Users.Add(user);
        _context.Computers.Add(computer);
        await _context.SaveChangesAsync();

        var existingStart = DateTime.UtcNow.AddHours(3);
        var existingEnd = existingStart.AddHours(2);

        _context.Bookings.Add(new Booking
        {
           Id = Guid.NewGuid(),
           UserId = user.Id,
           ComputerId = computer.Id,
           StartTime = existingStart,
           EndTime = existingEnd,
           TotalPrice = 500m,
           Status = BookingStatus.Active
        });
        await _context.SaveChangesAsync();

        var request = new CreateBookingRequest(computer.Id, existingStart.AddHours(1), existingEnd.AddHours(1));

        var act = async () => await _bookingService.CreateBookingAsync(user.Id, request);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*уже забронирован*");
    }

    [Fact]
    public async Task CancelBookingAsync_WhenMoreThanOneHourBeforeStart_ShouldRefund100Percent()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "gamer@test.ru", Balance = 200m };
        var computer = new Computer { Id = Guid.NewGuid(), Number = 4, Zone = ComputerZone.Standard, HourlyRate = 150m, IsActive = true };
        var booking = new Booking 
        { 
            Id = Guid.NewGuid(),
            UserId = user.Id,
            ComputerId = computer.Id,
            StartTime = DateTime.UtcNow.AddHours(3),
            EndTime = DateTime.UtcNow.AddHours(5),
            TotalPrice = 300m,
            Status = BookingStatus.Active
        };

        _context.Users.Add(user);
        _context.Computers.Add(computer);
        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        var result = await _bookingService.CancelBookingAsync(user.Id, booking.Id);

        result.Status.Should().Be(BookingStatus.Cancelled);
        var updatedUser = await _context.Users.FindAsync(user.Id);
        updatedUser!.Balance.Should().Be(500m);
    }

    public void Dispose() => _context.Dispose();
}