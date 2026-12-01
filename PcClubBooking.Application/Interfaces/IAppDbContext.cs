using Microsoft.EntityFrameworkCore;
using PcClubBooking.Domain.Entities;

namespace PcClubBooking.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Computer> Computers { get; }
    DbSet<Booking> Bookings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}