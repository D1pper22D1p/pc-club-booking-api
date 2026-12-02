using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using PcClubBooking.Application.Interfaces;
using PcClubBooking.Domain.Entities;
using PcClubBooking.Domain.Enums;
using PcClubBooking.Domain.Exceptions;

namespace PcClubBooking.Application.Bookings;

public class BookingService
{
    private readonly IAppDbContext _context;

    public BookingService(IAppDbContext context) => _context = context;

    public async Task<List<BookingDto>> GetUserBookingsAsync(Guid userId, CancellationToken ct = default)
    {
        return await _context.Bookings
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.StartTime)
            .Select(b => new BookingDto(
                b.Id,
                b.ComputerId,
                b.Computer.Number,
                b.Computer.Zone,
                b.StartTime,
                b.EndTime,
                b.TotalPrice,
                b.Status))
            .ToListAsync(ct);
    }

    public async Task<BookingDto> CreateBookingAsync(Guid userId, CreateBookingRequest request, CancellationToken ct = default)
    {
        if (request.EndTimeUtc <= request.StartTimeUtc)
            throw new BusinessRuleException("Время окончания должно быть позже времени начала.");
        
        if (request.StartTimeUtc < DateTime.UtcNow.AddMinutes(-1))
            throw new BusinessRuleException("Нельзя забронировать компьютер в прошлом.");

        var duration = request.EndTimeUtc - request.StartTimeUtc;
        if (duration.TotalMinutes < 30)
            throw new BusinessRuleException("Минимальное время бронирования — 30 минут.");

        await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct);

        try
        {
            var computer = await _context.Computers
                .FirstOrDefaultAsync(c => c.Id == request.ComputerId, ct)
                ?? throw new NotFoundException("Компьютер не найден.");

            if (!computer.IsActive)
                throw new BusinessRuleException("Этот компьютер сейчас на обслуживании и не доступен для брони.");

            var IsOccupied = await _context.Bookings.AnyAsync(b =>
                b.ComputerId == request.ComputerId &&
                b.Status == BookingStatus.Active &&
                b.StartTime < request.EndTimeUtc &&
                b.EndTime > request.StartTimeUtc, ct);
            
            if (IsOccupied)
                throw new BusinessRuleException("Компьютер уже забронирован на это время.");

            var hours = (decimal)duration.TotalHours;
            var totalPrice = Math.Round(hours * computer.HourlyRate, 2);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Id == userId, ct)
                ?? throw new NotFoundException("Пользователь не найден.");
            
            if (user.Balance < totalPrice)
                throw new BusinessRuleException($"Недостаточно средств. Нужно {totalPrice} руб., на балансе {user.Balance} руб.");

            user.Balance -= totalPrice;

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                ComputerId = computer.Id,
                StartTime = DateTime.SpecifyKind(request.StartTimeUtc, DateTimeKind.Utc),
                EndTime = DateTime.SpecifyKind(request.EndTimeUtc, DateTimeKind.Utc),
                TotalPrice = totalPrice,
                Status = BookingStatus.Active
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync(ct);

            await transaction.CommitAsync(ct);

            return new BookingDto(
                booking.Id,
                computer.Id,
                computer.Number,
                computer.Zone,
                booking.StartTime,
                booking.EndTime,
                booking.TotalPrice,
                booking.Status);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }

    public async Task<BookingDto> CancelBookingAsync(Guid userId, Guid bookingId, CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);

        try
        {
            var booking = await _context.Bookings
                .Include(b => b.Computer)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.Id == bookingId && b.UserId == userId, ct)
                ?? throw new NotFoundException("Бронь не найдена.");

            if (booking.Status != BookingStatus.Active)
                throw new BusinessRuleException("Можно отменить только активную бронь.");

            if (booking.StartTime <= DateTime.UtcNow)
                throw new BusinessRuleException("Нельзя отменить сеанс, который уже начался.");

            var timeUntilStart = booking.StartTime - DateTime.UtcNow;
            var refundAmount = timeUntilStart.TotalHours >= 1
                ? booking.TotalPrice
                : Math.Round(booking.TotalPrice * 0.5m, 2);

            booking.Status = BookingStatus.Cancelled;
            booking.User.Balance += refundAmount;

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return new BookingDto(
                booking.Id,
                booking.ComputerId,
                booking.Computer.Number,
                booking.Computer.Zone,
                booking.StartTime,
                booking.EndTime,
                booking.TotalPrice,
                booking.Status);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}