using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.DoctorAvailability.Shared;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.DoctorAvailability.Internals.Infrastructure.Db;

public class SlotRepo : ISlotRepo
{
    private readonly SlotDbContext dbContext;

    public SlotRepo(SlotDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task AddSlot(Slot slot)
    {
        await dbContext.AddAsync(slot);
    }

    public async Task<SlotDto> GetById(Guid id)
    {
         return await dbContext.Slots.Where(s => s.Id == id).Select(Mapper.SlotToSlotDto()).FirstOrDefaultAsync();  
    }

    public async Task SaveChanges()
    {
        await dbContext.SaveChangesAsync();
    }

    public async Task<AllSlotsDto> GetSlots()
    {
        List<SlotDto> list = await dbContext.Slots.Where(s => s.IsReserved == false).Select(Mapper.SlotToSlotDto()).ToListAsync();
        return new AllSlotsDto(list);
    }

    public async Task<List<SlotExt>> GetAvailableSlotsExt()
    {
        return await dbContext.Slots.Where(s => s.IsReserved == false).Select(Mapper.SlotToSlotExt()).ToListAsync();
    }

    public async Task<bool> IsExist(Guid id)
    {
       return await dbContext.Slots.AnyAsync(s=>s.Id==id);
    }

    public async Task<Slot> GetSlotById(Guid id)
    {
        return await dbContext.Slots.Where(s => s.Id == id).FirstOrDefaultAsync();
    }

    public async Task<bool> IsAvailable(Guid id)
    {
        return await dbContext.Slots.AnyAsync(s => s.Id == id && s.IsReserved == false);
    }
}
