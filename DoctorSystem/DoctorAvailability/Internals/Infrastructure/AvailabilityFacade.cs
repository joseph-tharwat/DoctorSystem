using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.DoctorAvailability.Shared;
using DoctorSystem.Shared.Result;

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

    public async Task<Res<bool>> SlotIsAvailable(Guid id)
    {
        bool isAvailable = await repo.IsAvailable(id);
        if (isAvailable)
            return Res<bool>.Success(isAvailable);

        return Res<bool>.Failure(ErrorNotes.NoSlotsFound);
    }

    public async Task<Res> ReserveSlot(Guid id)
    {
        Slot? slot = await repo.GetSlotById(id);
        if(slot == null)
        {
            return Res.Failure(ErrorNotes.SlotNotExist);
        }

        Res result = slot.Reserve();
        if(result.IsFailure)
        {
            return result;
        }

        await repo.SaveChanges();
        return result;
    }
}
