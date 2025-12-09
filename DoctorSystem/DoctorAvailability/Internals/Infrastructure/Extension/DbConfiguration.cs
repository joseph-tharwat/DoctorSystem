using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Internals.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.DoctorAvailability.Internals.Infrastructure.Extension;

public static class DbConfiguration
{
    public static IServiceCollection InjectAvailabilityDbContextSqlServer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SlotDbContext>(option => option.UseSqlServer(configuration.GetConnectionString("Availability")));
        return services;
    }
    public static IServiceCollection InjectAvailabilityRepos(this IServiceCollection services)
    {
        services.AddScoped<ISlotRepo, SlotRepo>();
        return services;
    }

}
