using EyeCare.Api.Common.Constants;
using EyeCare.Api.DTOs.Appointments;
using FluentValidation;

namespace EyeCare.Api.Validators;

public sealed class CreateSlotsRequestValidator : AbstractValidator<CreateSlotsRequest>
{
    public CreateSlotsRequestValidator()
    {
        RuleFor(x => x.Date).NotEmpty().WithMessage("Date is required");

        RuleFor(x => x.SlotMinutes)
            .InclusiveBetween(10, 120).WithMessage("Slot length must be between 10 and 120 minutes");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time");

        RuleFor(x => x.EndTime)
            .Must((x, end) => (end - x.StartTime).TotalMinutes % x.SlotMinutes == 0)
            .When(x => x.EndTime > x.StartTime && x.SlotMinutes is >= 10 and <= 120)
            .WithMessage("The period must divide evenly into slots");
    }
}

public sealed class SlotRangeRequestValidator : AbstractValidator<SlotRangeRequest>
{
    public SlotRangeRequestValidator()
    {
        RuleFor(x => x.To)
            .Must((x, to) => to >= x.From)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("To must not be before From");
    }
}

public sealed class BookAppointmentRequestValidator : AbstractValidator<BookAppointmentRequest>
{
    public BookAppointmentRequestValidator()
    {
        RuleFor(x => x.SlotId).GreaterThan(0).WithMessage("Slot is required");

        RuleFor(x => x.Type)
            .Must(type => AppointmentTypes.All.Contains(type))
            .WithMessage("Type must be InPerson, Video or FollowUp");

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes must not exceed 1000 characters");
    }
}

public sealed class UpdateAppointmentStatusRequestValidator : AbstractValidator<UpdateAppointmentStatusRequest>
{
    public UpdateAppointmentStatusRequestValidator()
    {
        RuleFor(x => x.Status)
            .Must(status => status is AppointmentStatuses.Completed or AppointmentStatuses.NoShow)
            .WithMessage("Status must be Completed or NoShow");
    }
}

public sealed class AppointmentListRequestValidator : AbstractValidator<AppointmentListRequest>
{
    public AppointmentListRequestValidator()
    {
        RuleFor(x => x.Page)
            .InclusiveBetween(1, 100_000).WithMessage("Page must be between 1 and 100000");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 50).WithMessage("Page size must be between 1 and 50");

        RuleFor(x => x.Status)
            .Must(status => AppointmentStatuses.All.Contains(status))
            .When(x => !string.IsNullOrEmpty(x.Status))
            .WithMessage("Status must be Scheduled, Completed, Cancelled or NoShow");

        RuleFor(x => x.To)
            .Must((x, to) => to >= x.From)
            .When(x => x.From.HasValue && x.To.HasValue)
            .WithMessage("To must not be before From");
    }
}
