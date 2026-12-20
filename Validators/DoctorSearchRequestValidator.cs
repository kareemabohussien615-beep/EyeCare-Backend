using EyeCare.Api.DTOs.Doctors;
using FluentValidation;

namespace EyeCare.Api.Validators;

public sealed class DoctorSearchRequestValidator : AbstractValidator<DoctorSearchRequest>
{
    public DoctorSearchRequestValidator()
    {
        RuleFor(x => x.Page)
            .InclusiveBetween(1, 100_000).WithMessage("Page must be between 1 and 100000");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("Page size must be between 1 and 50");

        RuleFor(x => x.Name)
            .MaximumLength(150).WithMessage("Name must not exceed 150 characters");

        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City must not exceed 100 characters");
    }
}
