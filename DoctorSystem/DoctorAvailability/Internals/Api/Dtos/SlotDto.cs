using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Dtos
{
    public class SlotDto:IRes
    {
        public Guid Id { get; set; }
        public DateTime Date {  get; set; }
        public bool IsReserved { get; set; }
        public SlotDto(Guid id, DateTime date, bool isReserved)
        {
            Id = id;
            Date = date;
            IsReserved = isReserved;    
        }
    }
}
