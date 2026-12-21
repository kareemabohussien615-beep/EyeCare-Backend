using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;

namespace EyeCare.Api.Data;

/// <summary>
/// Development-only startup seeder. Replaces the fake password hashes in the
/// seeded accounts with BCrypt hashes of the documented dev password so they can log in.
/// Existing BCrypt hashes are left untouched, making repeated runs idempotent.
/// </summary>
public static partial class DevDataSeeder
{
    private const string DefaultPassword = "Password@123";
    private const int WorkFactor = 12;

    public static async Task<int> SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);

        var users = await context.Users.ToListAsync(cancellationToken);
        var updated = 0;

        foreach (var user in users)
        {
            if (IsBCryptHash(user.PasswordHash))
            {
                continue;
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(DefaultPassword, WorkFactor);
            updated++;
        }

        if (updated > 0)
        {
            await context.SaveChangesAsync(cancellationToken);
        }

        return updated;
    }

    internal static bool IsBCryptHash(string? hash)
    {
        return !string.IsNullOrWhiteSpace(hash) && BCryptHashPattern().IsMatch(hash);
    }

    [GeneratedRegex(@"^\$2[abxy]\$\d{2}\$[./A-Za-z0-9]{53}$", RegexOptions.CultureInvariant)]
    private static partial Regex BCryptHashPattern();
}
