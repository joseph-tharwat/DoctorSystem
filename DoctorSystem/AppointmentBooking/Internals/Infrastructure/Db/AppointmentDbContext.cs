using DoctorSystem.AppointmentBooking.Internals.Domain;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure.Db;

public class AppointmentDbContext:DbContext
{
    public DbSet<Appointment> Appointments { get; private set; }
    public AppointmentDbContext(DbContextOptions<AppointmentDbContext> options):base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Appointment>()
            .HasKey(a => a.Id);
    }
}
