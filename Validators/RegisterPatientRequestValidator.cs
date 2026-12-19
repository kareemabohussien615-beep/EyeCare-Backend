using EyeCare.Api.DTOs.Auth;
using FluentValidation;

namespace EyeCare.Api.Validators;

public sealed class RegisterPatientRequestValidator : AbstractValidator<RegisterPatientRequest>
{
    private static readonly string[] Genders = ["Male", "Female"];

    public RegisterPatientRequestValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.Phone).ValidPhone();

        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required")
            .MaximumLength(100).WithMessage("Full name must not exceed 100 characters");

        RuleFor(x => x.Gender)
            .NotEmpty().WithMessage("Gender is required")
            .Must(g => Genders.Contains(g, StringComparer.OrdinalIgnoreCase))
            .WithMessage("Gender must be Male or Female");

        RuleFor(x => x.BirthDate)
            .Must(d => d < DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Birth date must be in the past")
            .Must(d => d > DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-120))
            .WithMessage("Birth date is not valid");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required")
            .MaximumLength(255).WithMessage("Address must not exceed 255 characters");
    }
}