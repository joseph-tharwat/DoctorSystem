using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.AppointmentManagement.Internals.Application.Cmd;

public class MarkAppointmentCompleteCmd:ICmd
{
    public Guid AppointmentId { get; }
    public MarkAppointmentCompleteCmd(Guid appointmentId)
    {
        AppointmentId = appointmentId;
    }
}
