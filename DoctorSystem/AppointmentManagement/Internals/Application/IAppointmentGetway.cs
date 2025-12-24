using DoctorSystem.DoctorAvailability.Shared;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Application;

public interface IAppointmentGetway
{
    public Task<List<SlotExt>> GetAvailableAppointments();
    public Task<Res> ReserveAppointment(Guid slotId);
    public Task<Res<bool>> AppointmentIsAvailable(Guid slotId);
    public Task<Res<bool>> PatientIsExist(Guid patientId);
}
