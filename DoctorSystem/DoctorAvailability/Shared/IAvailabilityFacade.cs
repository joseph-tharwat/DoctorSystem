
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Shared;

public interface IAvailabilityFacade
{
    public Task<List<SlotExt>> GetAvailableSlots();
    public Task<Res> ReserveSlot(Guid id);
    public Task<Res<bool>> SlotIsAvailable(Guid id);
}
