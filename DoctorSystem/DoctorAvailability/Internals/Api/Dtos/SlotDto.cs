using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Dtos;

public class SlotDto:IRes
{
    public Guid Id { get; }
    public DateTime Date {  get; }
    public bool IsReserved { get; }
    public SlotDto(Guid id, DateTime date, bool isReserved)
    {
        Id = id;
        Date = date;
        IsReserved = isReserved;    
    }
}
