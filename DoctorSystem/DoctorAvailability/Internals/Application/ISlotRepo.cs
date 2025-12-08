using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.DoctorAvailability.Shared;

namespace DoctorSystem.DoctorAvailability.Internals.Application
{
    public interface ISlotRepo
    {
        public Task AddSlot(Slot slot);
        public Task<SlotDto> GetById(Guid id);
        public Task<AllSlotsDto> GetSlots();
        public Task<List<SlotExt>> GetAvailableSlotsExt();

        public Task SaveChanges();
    }
}
