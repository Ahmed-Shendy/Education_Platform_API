
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Education_Platform.Settings;

public class RefreshTokenCleanupService : BackgroundService
{
    private readonly ILogger<RefreshTokenCleanupService> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly TimeSpan _cleanupInterval = TimeSpan.FromDays(3); //.FromSeconds(30);
    public RefreshTokenCleanupService(
        ILogger<RefreshTokenCleanupService> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Refresh Token Cleanup Service is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            //try
            //{
                await CleanupExpiredRefreshTokens(stoppingToken);
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "An error occurred while cleaning up expired refresh tokens.");
            //}

            await Task.Delay(_cleanupInterval, stoppingToken);
        }

        _logger.LogInformation("Refresh Token Cleanup Service is stopping.");
    }

    private async Task CleanupExpiredRefreshTokens(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); 

        _logger.LogInformation("Starting cleanup of expired refresh tokens.");

        // الحصول على جميع المستخدمين مع الـ RefreshTokens
        var usersWithTokens = await dbContext.Users
            .Include(u => u.RefreshTokens)
            .Where(u => u.RefreshTokens.Any())
            .ToListAsync(cancellationToken);

        int totalRemoved = 0;

        foreach (var user in usersWithTokens)
        {
            // الحصول على الـ RefreshTokens المنتهية أو غير النشطة
            var tokensToRemove = user.RefreshTokens
                .Where(rt => !rt.IsActive || rt.RevokedOn != null ) // أو rt.IsExpired حسب احتياجك
                .ToList();

            if (tokensToRemove.Any())
            {
                foreach (var token in tokensToRemove)
                {
                    user.RefreshTokens.Remove(token);
                }

                totalRemoved += tokensToRemove.Count;
                _logger.LogInformation($"Removed {tokensToRemove.Count} expired tokens for UserId {user.Id}");
            }
        }

        if (totalRemoved > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
            _logger.LogInformation($"Successfully removed {totalRemoved} expired refresh tokens.");
        }
        else
        {
            _logger.LogInformation("No expired refresh tokens found to remove.");
        }
    }
}