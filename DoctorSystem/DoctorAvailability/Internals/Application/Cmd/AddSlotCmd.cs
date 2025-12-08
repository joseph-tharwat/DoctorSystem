using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Cmd
{
    public class AddSlotCmd:ICmd
    {
        public DateTime Date { get; }
        public AddSlotCmd(DateTime date)
        {
            Date=date;            
        }
    }
}
