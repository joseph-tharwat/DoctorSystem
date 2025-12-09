using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Domain;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid SlotId { get; private set; }
    public Guid PatientId { get; private set; }
    private Appointment()
    {
        
    }
    private Appointment(Guid slotId, Guid patientId)
    {
        SlotId=slotId;
        PatientId=patientId;
    }

    public static Res<Appointment> Create(Guid slotId, Guid patientId)
    {
        return  Res<Appointment>.Success(new Appointment(slotId, patientId));
    }
}
