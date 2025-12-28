using DoctorSystem.AppointmentBooking.Internals.Domain;

namespace DoctorSystem.AppointmentBooking.Internals.Application;

public interface IAppointmentRepo
{
    public Task AddAppointment(Appointment appointment);
    public Task SaveChanges();
    public Task BeginTransaction();
    public Task CommitTransaction();
    public Task RollBackTransaction();
    Task<Appointment?> GetAppointmentById(Guid id);
}