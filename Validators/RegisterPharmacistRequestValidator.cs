using EyeCare.Api.DTOs.Auth;
using FluentValidation;

namespace EyeCare.Api.Validators;

public sealed class RegisterPharmacistRequestValidator : AbstractValidator<RegisterPharmacistRequest>
{
    public RegisterPharmacistRequestValidator()
    {
        RuleFor(x => x.Email).ValidEmail();
        RuleFor(x => x.Password).StrongPassword();
        RuleFor(x => x.Phone).ValidPhone();

        RuleFor(x => x.PharmacyId)
            .GreaterThan(0).WithMessage("Pharmacy is required");

        RuleFor(x => x.LicenseNo)
            .NotEmpty().WithMessage("License number is required")
            .MaximumLength(50).WithMessage("License number must not exceed 50 characters");

        RuleFor(x => x.HireDate)
            .Must(d => d <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Hire date must not be in the future");
    }
}