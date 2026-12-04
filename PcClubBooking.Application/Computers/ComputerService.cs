using Microsoft.EntityFrameworkCore;
using PcClubBooking.Application.Interfaces;
using PcClubBooking.Domain.Entities;
using PcClubBooking.Domain.Enums;
using PcClubBooking.Domain.Exceptions;

namespace PcClubBooking.Application.Computers;

public class ComputerService
{
    private readonly IAppDbContext _context;

    public ComputerService(IAppDbContext context) => _context = context;

    public async Task<List<ComputerDto>> GetAllAsync(CancellationToken ct = default)
    {
        return await _context.Computers
            .AsNoTracking()
            .OrderBy(c => c.Number)
            .Select(c => new ComputerDto(c.Id, c.Number, c.Zone, c.Specs, c.HourlyRate, c.IsActive))
            .ToListAsync(ct);
    }

    public async Task<List<ComputerDto>> GetAvailableAsync(DateTime startUtc, DateTime endUtc, CancellationToken ct = default)
    {
        if (endUtc <= startUtc) 
            throw new BusinessRuleException("Время окончания должно быть позже времени начала.");

        return await _context.Computers
            .AsNoTracking()
            .Where(c => c.IsActive)
            .Where(c => !c.Bookings.Any(b =>
                b.Status == BookingStatus.Active &&
                b.StartTime < endUtc &&
                b.EndTime > startUtc))
            .OrderBy(c => c.Number)
            .Select(c => new ComputerDto(c.Id, c.Number, c.Zone, c.Specs, c.HourlyRate, c.IsActive))
            .ToListAsync(ct);
    }

    public async Task<ComputerDto> CreateAsync(CreateComputerRequest request, CancellationToken ct = default)
    {
        var exists = await _context.Computers.AnyAsync(c => c.Number == request.Number, ct);

        if (exists)
            throw new BusinessRuleException($"Компьютер с номером {request.Number} уже существует.");

        var computer = new Computer
        {
          Id = Guid.NewGuid(),
          Number = request.Number,
          Zone = request.Zone,
          Specs = request.Specs,
          HourlyRate = request.HourlyRate,
          IsActive = true  
        };

        _context.Computers.Add(computer);
        await _context.SaveChangesAsync(ct);
        
        return new ComputerDto(computer.Id, computer.Number, computer.Zone, computer.Specs, computer.HourlyRate, computer.IsActive);
    }

    public async Task<ComputerDto> UpdateStatusAsync(Guid id, bool isActive, CancellationToken ct = default)
    {
        var computer = await _context.Computers.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new BusinessRuleException("Компьютер не найден.");
        
        computer.IsActive = isActive;
        await _context.SaveChangesAsync(ct);

        return new ComputerDto(computer.Id, computer.Number, computer.Zone, computer.Specs, computer.HourlyRate, computer.IsActive);
    }
}