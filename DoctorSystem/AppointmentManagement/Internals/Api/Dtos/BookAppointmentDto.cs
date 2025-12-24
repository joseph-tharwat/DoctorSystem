namespace DoctorSystem.AppointmentBooking.Internals.Api.Dtos;

public class BookAppointmentDto
{
    public Guid slotId { get; set; }
    public Guid patientId { get; set; }

    public BookAppointmentDto(Guid slotId, Guid patientId)
    {
        this.slotId = slotId;
        this.patientId = patientId;
    }
}
