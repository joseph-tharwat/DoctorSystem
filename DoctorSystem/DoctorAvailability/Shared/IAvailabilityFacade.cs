
namespace DoctorSystem.DoctorAvailability.Shared;

public interface IAvailabilityFacade
{
    public Task<List<SlotExt>> GetAvailableSlots();
}
