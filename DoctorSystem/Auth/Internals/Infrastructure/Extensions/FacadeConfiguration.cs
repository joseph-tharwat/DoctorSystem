using DoctorSystem.Auth.Shared;

namespace DoctorSystem.Auth.Internals.Infrastructure.Extensions;

public static class FacadeConfiguration
{
    public static IServiceCollection InjectAuthFacade(this IServiceCollection services)
    {
        services.AddScoped<IAuthFacade, AuthFacade>();
        return services;
    }
}
