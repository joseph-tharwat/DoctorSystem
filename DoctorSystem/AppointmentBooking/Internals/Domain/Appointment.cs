namespace DoctorSystem.AppointmentBooking.Internals.Domain;

public class Appointment
{
    public Guid Id { get; }
    public Guid SlotId { get; }
    public Guid PatientId { get; }
    public Appointment(Guid slotId, Guid patientId)
    {
        SlotId=slotId;
        PatientId=patientId;
    }
}
