using DoctorSystem.DoctorAvailability.Internals.Domain;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.DoctorAvailability.Internals.Infrastructure.Db;

public class SlotDbContext: DbContext
{
    public DbSet<Slot> Slots { get; private set; }
    
    public SlotDbContext(DbContextOptions<SlotDbContext> options):base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Slot>()
            .HasQueryFilter(s => s.IsDeleted == false);

        modelBuilder.Entity<Slot>()
            .HasKey(s => s.Id);
    }
}
