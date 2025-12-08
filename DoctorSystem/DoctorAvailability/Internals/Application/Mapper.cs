
using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Application.Cmd;
using DoctorSystem.DoctorAvailability.Internals.Application.Rqt;
using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.DoctorAvailability.Shared;
using System.Linq.Expressions;

namespace DoctorSystem.DoctorAvailability.Internals.Application;

public static class Mapper
{
    public static AddSlotCmd ToAddSlotCmd(DateTime date)
    {
        var cmd = new AddSlotCmd(date);
        return cmd; 
    }

    public static ShowSlotRqt ToShowSlotRqt(Guid slotId)
    {
        var rqt = new ShowSlotRqt(slotId);
        return rqt;
    }

    public static Expression<Func<Slot,SlotDto>> SlotToSlotDto()
    {
        return slot => new SlotDto(slot.Id, slot.Date, slot.IsReserved);
    }

    public static Expression<Func<Slot, SlotExt>> SlotToSlotExt()
    {
        return slot => new SlotExt(slot.Id, slot.Date);
    }
}

