using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Cmd
{
    public class AddSlotHandler : ICmdHandler<AddSlotCmd>
    {
        private readonly ISlotRepo repo;

        public AddSlotHandler(ISlotRepo repo)
        {
            this.repo = repo;
        }

        public async Task<Res> Handle(AddSlotCmd cmd)
        {
            var slot = Slot.Create(cmd.Date);
            try
            {
                await repo.AddSlot(slot);
                await repo.SaveChanges();
                return Res.Success();
            }
            catch (Exception ex)
            {
                return Res.Failure(ErrorNotes.InternalError);
            }
        
        }
    }
}
