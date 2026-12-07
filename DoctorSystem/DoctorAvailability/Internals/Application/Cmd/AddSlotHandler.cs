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

    public async Task<Res> Handle(AddSlotCmd cmd, CancellationToken cancellationToken = default)
    {
        Res<Slot> slot = Slot.Create(cmd.Date);
        if (slot.IsFailure)
        {
            return Res.Failure(slot.ErrorNotes);
        }
        await repo.AddSlot(slot.Data!);
        await repo.SaveChanges();

        return Res.Success();
    }
}
