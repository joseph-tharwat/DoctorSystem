

using DoctorSystem.PatientManagement.Internals.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.PatientManagement.Internals.Infrastructure.Extensions;

public static class DbConfiguration
{
    public static IServiceCollection InjectPatientDbContextSqlServer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<PatientDbContext>(option => option.UseSqlServer(configuration.GetConnectionString("Patient")));
        return services;
    }

}
