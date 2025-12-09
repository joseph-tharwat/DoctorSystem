using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Domain;
using Microsoft.EntityFrameworkCore.Storage;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure.Db;

public class AppointmentRepo : IAppointmentRepo
{
    private readonly AppointmentDbContext dbContext;
    private IDbContextTransaction transaction { get; set; }

    public AppointmentRepo(AppointmentDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task AddAppointment(Appointment appointment)
    {
        await dbContext.Appointments.AddAsync(appointment);    
    }

    public async Task BeginTransaction()
    {
        transaction = await dbContext.Database.BeginTransactionAsync();
    }

    public async Task CommitTransaction()
    {
        await transaction.CommitAsync();
        transaction.Dispose();
    }

    public async Task RollBackTransaction()
    {
        await transaction.RollbackAsync();
        transaction.Dispose();  
    }

    public async Task SaveChanges()
    {
        await dbContext.SaveChangesAsync();
    }
}
