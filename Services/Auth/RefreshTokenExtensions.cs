using EyeCare.Api.Models;
using EyeCare.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Services.Auth;

public static class RefreshTokenExtensions
{
    /// <summary>Signs the user out everywhere. Runs at once, without SaveChanges.</summary>
    public static Task RevokeAllAsync(
        this IRepository<RefreshToken> tokens, int userId, CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;

        return tokens.Query()
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.RevokedAt, now), cancellationToken);
    }
}
