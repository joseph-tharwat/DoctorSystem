using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Cmd;

public class AddSlotHandler : ICmdHandler<AddSlotCmd>
{
    private readonly ISlotRepo repo;

    public AddSlotHandler(ISlotRepo repo)
    {
        this.repo = repo;
    }

    public async Task<Res> Handle(AddSlotCmd cmd)
    {
        Res<Slot> slot = Slot.Create(cmd.Date);
        
        await repo.AddSlot(slot.Data);
        await repo.SaveChanges();

        return Res.Success();
    }
}
