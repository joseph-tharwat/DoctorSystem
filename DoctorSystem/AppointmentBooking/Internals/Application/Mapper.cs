using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Shared;
using System.Linq.Expressions;

namespace DoctorSystem.AppointmentBooking.Internals.Application;

public static class Mapper
{
    public static Expression<Func<SlotExt, AvailableAppointmentDto>> SlotExtToAvailableAppointmentDto()
    {
        return slot => new AvailableAppointmentDto(slot.Id, slot.Date);
    }
}
