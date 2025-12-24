using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.AppointmentManagement.Internals.Application.Cmd;

public class MarkAppointmentCancelCmd:ICmd
{
    public Guid AppointmentId { get; }
    public MarkAppointmentCancelCmd(Guid appointmentId)
    {
        AppointmentId = appointmentId;
    }
}
