using DoctorSystem.PatientManagement.Internals.Application;
using DoctorSystem.PatientManagement.Internals.Infrastructure;

namespace DoctorSystem.PatientManagement.Internals.Infrastructure.Extensions;

public static class GetwayConfiguration
{
    public static IServiceCollection InjectPatientGetway(this IServiceCollection services)
    {
        services.AddScoped<IPatientGetway, PatientGetway>();
        return services;
    }
}
