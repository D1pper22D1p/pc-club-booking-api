using Microsoft.EntityFrameworkCore;
using PcClubBooking.Application.Interfaces;
using PcClubBooking.Domain.Entities;

namespace PcClubBooking.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Computer> Computers => Set<Computer>();
    public DbSet<Booking> Bookings => Set<Booking>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        //setting Users table
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.HasIndex(u => u.Email).IsUnique(); // Email должен быть уникальным
            entity.Property(u => u.Email).IsRequired().HasMaxLength(255);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Balance).HasPrecision(18, 2); // Точность для денег
        });

        //setting Computers table
        modelBuilder.Entity<Computer>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.HasIndex(c => c.Number).IsUnique(); // В клубе не может быть два ПК №5
            entity.Property(c => c.Specs).IsRequired().HasMaxLength(500);
            entity.Property(c => c.HourlyRate).HasPrecision(18, 2);
        });

        //setting Bookings table
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.TotalPrice).HasPrecision(18, 2);

            entity.HasIndex(b => new { b.ComputerId, b.StartTime, b.EndTime });

            entity.HasOne(b => b.User)
                  .WithMany(u => u.Bookings)
                  .HasForeignKey(b => b.UserId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Computer)
                  .WithMany(c => c.Bookings)
                  .HasForeignKey(b => b.ComputerId)
                  .OnDelete(DeleteBehavior.Restrict);
        });
    }
}