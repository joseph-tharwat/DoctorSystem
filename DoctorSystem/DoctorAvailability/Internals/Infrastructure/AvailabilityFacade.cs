using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Shared;

namespace DoctorSystem.DoctorAvailability.Internals.Infrastructure;

public class AvailabilityFacade:IAvailabilityFacade
{
    private readonly ISlotRepo repo;

    public AvailabilityFacade(ISlotRepo repo)
    {
        this.repo = repo;
    }

    public async Task<List<SlotExt>> GetAvailableSlots()
    {
        return await repo.GetAvailableSlotsExt();
    }
}
