using DoctorSystem.PatientManagement.Internals.Domain;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.PatientManagement.Internals.Infrastructure.Db;

public class PatientDbContext : DbContext
{
    public DbSet<Patient> Patients { get; set; }

    public PatientDbContext(DbContextOptions<PatientDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Patient>()
            .HasKey(p=>p.Id);
    }
}
