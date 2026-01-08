using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure.Db;

public class AppointmentRepo : IAppointmentRepo
{
    private readonly AppointmentDbContext dbContext;

    public AppointmentRepo(AppointmentDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task AddAppointment(Appointment appointment)
    {
        await dbContext.Appointments.AddAsync(appointment);    
    }

    public async Task SaveChanges()
    {
        await dbContext.SaveChangesAsync();
    }

    public async Task<Appointment?> GetAppointmentById(Guid id)
    {
        return await dbContext.Appointments.FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task DeleteAppointment(Appointment appointment)
    {
        dbContext.Remove(appointment);
    }
}
