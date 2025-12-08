using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Dtos
{
    public class AllSlotsDto:IRes
    {
        public List<SlotDto> Slots { get; set; }
        public AllSlotsDto(List<SlotDto> slots)
        {
            Slots = slots;
        }
    }
}
