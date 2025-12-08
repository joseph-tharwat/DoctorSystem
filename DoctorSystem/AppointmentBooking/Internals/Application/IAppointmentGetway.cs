using DoctorSystem.DoctorAvailability.Shared;

namespace DoctorSystem.AppointmentBooking.Internals.Application;

public interface IAppointmentGetway
{
    public Task<List<SlotExt>> GetAvailableAppointments();
}
