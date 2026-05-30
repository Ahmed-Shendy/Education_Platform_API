
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Education_Platform.Settings;

public class BackgroundJobServiceBase 
    ( ILogger<BackgroundJobServiceBase> logger , ApplicationDbContext applicationDbContext)

{
    private readonly ILogger<BackgroundJobServiceBase> _logger = logger;
    public ApplicationDbContext dbContext = applicationDbContext;



    public async Task CleanupExpiredRefreshTokens()
    {
        //using var scope = _serviceProvider.CreateScope();
        //var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>(); 

        _logger.LogInformation("Starting cleanup of expired refresh tokens.");

        // الحصول على جميع المستخدمين مع الـ RefreshTokens
        var usersWithTokens = await dbContext.Users
            .Include(u => u.RefreshTokens)
            .Where(u => u.RefreshTokens.Any())
            .ToListAsync();

        int totalRemoved = 0;

        foreach (var user in usersWithTokens)
        {
            // الحصول على الـ RefreshTokens المنتهية أو غير النشطة
            var tokensToRemove = user.RefreshTokens
                .Where(rt => !rt.IsActive || rt.RevokedOn != null ) 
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
            await dbContext.SaveChangesAsync();
            _logger.LogInformation($"Successfully removed {totalRemoved} expired refresh tokens.");
        }
        else
        {
            _logger.LogInformation("No expired refresh tokens found to remove.");
        }
    }
}