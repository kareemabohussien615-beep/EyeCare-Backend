using EyeCare.Api.Common.Constants;
using EyeCare.Api.DTOs.Admin;
using FluentValidation;

namespace EyeCare.Api.Validators;

public sealed class UpdateDoctorVerificationRequestValidator : AbstractValidator<UpdateDoctorVerificationRequest>
{
    public UpdateDoctorVerificationRequestValidator()
    {
        RuleFor(x => x.Status).ValidVerificationStatus();
        RuleFor(x => x.Reason).MaximumLength(500).WithMessage("Reason must not exceed 500 characters");
    }
}

public sealed class UpdatePharmacyVerificationRequestValidator : AbstractValidator<UpdatePharmacyVerificationRequest>
{
    public UpdatePharmacyVerificationRequestValidator()
    {
        RuleFor(x => x.Status).ValidVerificationStatus();
    }
}

public sealed class UpdateUserStatusRequestValidator : AbstractValidator<UpdateUserStatusRequest>
{
    public UpdateUserStatusRequestValidator()
    {
        RuleFor(x => x.IsActive).NotNull().WithMessage("IsActive is required");
    }
}

file static class AdminRules
{
    private static readonly string[] Statuses =
        [VerificationStatuses.Pending, VerificationStatuses.Verified, VerificationStatuses.Rejected];

    public static IRuleBuilderOptions<T, string> ValidVerificationStatus<T>(this IRuleBuilder<T, string> rule)
        => rule.Must(Statuses.Contains).WithMessage("Status must be Pending, Verified or Rejected");
}
