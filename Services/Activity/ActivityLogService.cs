using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;

namespace EyeCare.Api.Services.Activity;

public sealed class ActivityLogService(
    IServiceScopeFactory scopeFactory,
    ILogger<ActivityLogService> logger) : IActivityLogService
{
    public async Task LogAsync(int userId, string action)
    {
        try
        {
            // Its own DbContext, so a failed insert cannot affect the caller's changes.
            await using var scope = scopeFactory.CreateAsyncScope();
            var uow = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            await uow.ActivityLogs.AddAsync(new ActivityLog { UserId = userId, Action = action });
            await uow.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not write activity {Action} for user {UserId}", action, userId);
        }
    }
}
