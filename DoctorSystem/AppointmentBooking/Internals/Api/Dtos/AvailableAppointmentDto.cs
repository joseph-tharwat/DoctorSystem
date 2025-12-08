using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Api.Dtos;

public class AvailableAppointmentDto:IRes
{
    public Guid SlotId { get; }
    public DateTime Date { get; set; }
    
    public AvailableAppointmentDto(Guid slotId, DateTime date)
    {
        SlotId = slotId;
        Date = date;
    }
}