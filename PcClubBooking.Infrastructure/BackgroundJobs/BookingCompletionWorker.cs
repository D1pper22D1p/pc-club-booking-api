using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using PcClubBooking.Domain.Enums;
using PcClubBooking.Infrastructure.Data;

namespace PcClubBooking.Infrastructure.BackgroundJobs;

public class BookingCompletionWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<BookingCompletionWorker> _logger;

    public BookingCompletionWorker(
        IServiceScopeFactory scopeFactory,
        ILogger<BookingCompletionWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Фоновый сервис завершения сеансов запущен.");

        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(1));

        while (!stoppingToken.IsCancellationRequested && await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await CompleteExpiresBookingsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при автоматическом завершении истёкших броней.");
            }
        }
    }

    private async Task CompleteExpiresBookingsAsync(CancellationToken ct)
    {
        await using var scope = _scopeFactory.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;

        var updatedCount = await dbContext.Bookings
            .Where(b => b.Status == BookingStatus.Active && b.EndTime <= now)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(b => b.Status, BookingStatus.Completed), ct);

        if (updatedCount > 0)
            _logger.LogInformation("Автоматически завершено {Count} истёкших игровых сеансов.", updatedCount);
    }
}