namespace EyeCare.Api.Common.Constants;

/// <summary>
/// Fixed BCrypt hash used by development seed accounts.
/// Plain text: Password@123. It is precomputed because EF Core seed data
/// must be deterministic; never call BCrypt.HashPassword inside HasData.
/// </summary>
public static class SeedPassword
{
    public const string Default =
        "$2a$12$yIizoueZt0agIkbMs83.Y.wc0cHUIgY9HCoFbUQWZY1589WpdTphG";
}
