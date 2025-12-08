using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Rqt
{
    public class ShowSlotRqt:IRqt
    {
        public Guid Id {  get; }
        public ShowSlotRqt(Guid id)
        {
            Id = id;
        }
    }
}
