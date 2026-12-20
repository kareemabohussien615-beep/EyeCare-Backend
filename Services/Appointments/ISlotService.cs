using EyeCare.Api.DTOs.Appointments;

namespace EyeCare.Api.Services.Appointments;

public interface ISlotService
{
    /// <summary>Free, future slots of a verified doctor.</summary>
    Task<IReadOnlyList<SlotDto>> GetFreeSlotsAsync(int doctorId, SlotRangeRequest range, CancellationToken cancellationToken = default);

    /// <summary>All slots of the signed-in doctor, booked or not.</summary>
    Task<IReadOnlyList<SlotDto>> GetOwnSlotsAsync(int doctorId, SlotRangeRequest range, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<SlotDto>> CreateSlotsAsync(int doctorId, CreateSlotsRequest request, CancellationToken cancellationToken = default);

    Task DeleteSlotAsync(int doctorId, int slotId, CancellationToken cancellationToken = default);
}
