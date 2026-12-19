using FluentValidation;

namespace EyeCare.Api.Validators;

/// <summary>
/// Rules shared by the three registration validators.
/// </summary>
public static class CommonValidationRules
{
    public static IRuleBuilderOptions<T, string> ValidEmail<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Email is not valid")
            .MaximumLength(100).WithMessage("Email must not exceed 100 characters");

    // Min 8 characters, upper, lower and a digit. BCrypt only uses the first 72 bytes,
    // so longer passwords are rejected instead of being silently cut.
    public static IRuleBuilderOptions<T, string> StrongPassword<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .MaximumLength(72).WithMessage("Password must not exceed 72 characters")
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain a lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain a digit");

    public static IRuleBuilderOptions<T, string> ValidPhone<T>(this IRuleBuilder<T, string> rule)
        => rule
            .NotEmpty().WithMessage("Phone is required")
            .Matches(@"^\+?[0-9]{8,15}$").WithMessage("Phone is not valid");
}