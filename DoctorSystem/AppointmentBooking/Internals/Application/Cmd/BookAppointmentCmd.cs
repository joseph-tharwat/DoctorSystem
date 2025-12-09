using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.AppointmentBooking.Internals.Application.Cmd;

public class BookAppointmentCmd:ICmd
{
    public Guid slotId { get; }
    public Guid patientId { get; }

    public BookAppointmentCmd(Guid slotId, Guid patientId)
    {
        this.slotId = slotId;
        this.patientId = patientId;
    }
}