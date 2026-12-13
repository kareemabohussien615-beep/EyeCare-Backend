using EyeCare.Api.Common.Constants;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

/// <summary>
/// Development-only seeding tasks. This is called from Program.cs only when
/// the host environment is Development.
/// </summary>
public static class DevDataSeeder
{
    private const string SeedPasswordPlainText = "Password@123";

    public static async Task SeedAsync(
        IServiceProvider services,
        CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();

        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger(nameof(DevDataSeeder));

        var usersWithPlaceholderHashes = await db.Users
            .Where(u => u.PasswordHash.StartsWith("demo-hash-") || u.PasswordHash == "test-hash")
            .ToListAsync(cancellationToken);

        if (usersWithPlaceholderHashes.Count == 0)
        {
            return;
        }

        if (!BCrypt.Net.BCrypt.Verify(SeedPasswordPlainText, SeedPassword.Default))
        {
            logger.LogError(
                "The fixed development seed password hash does not match the documented password. " +
                "Placeholder hashes were left unchanged.");
            return;
        }

        foreach (var user in usersWithPlaceholderHashes)
        {
            user.PasswordHash = SeedPassword.Default;
        }

        await db.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Replaced placeholder password hashes for {Count} development users.",
            usersWithPlaceholderHashes.Count);
    }
}
