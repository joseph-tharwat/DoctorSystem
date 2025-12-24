using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.AppointmentBooking.Internals.Application.Cmd;
using DoctorSystem.AppointmentManagement.Internals.Application.Cmd;
using DoctorSystem.DoctorAvailability.Shared;
using System.Linq.Expressions;

namespace DoctorSystem.AppointmentBooking.Internals.Application;

public static class Mapper
{
    public static Expression<Func<SlotExt, AvailableAppointmentDto>> SlotExtToAvailableAppointmentDto()
    {
        return slot => new AvailableAppointmentDto(slot.Id, slot.Date);
    }

    public static BookAppointmentCmd AppointmentDtoToAppointmentCmd(BookAppointmentDto appointmentDto)
    {
        return new BookAppointmentCmd(appointmentDto.slotId, appointmentDto.patientId);
    }

    public static MarkAppointmentCancelCmd ToMarkCancelCmd(Guid appointmentId)
    {
        return new MarkAppointmentCancelCmd(appointmentId);
    }

    internal static MarkAppointmentCompleteCmd ToMarkCompleteCmd(Guid appointmentId)
    {
        return new MarkAppointmentCompleteCmd(appointmentId);
    }
}
