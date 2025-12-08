using DoctorSystem.DoctorAvailability.Shared;

namespace DoctorSystem.DoctorAvailability.Internals.Infrastructure.Extension
{
    public static class FacadeConfiguration
    {
        public static IServiceCollection InjectSlotFacade(this IServiceCollection services)
        {
            services.AddScoped<IAvailabilityFacade, AvailabilityFacade>();
            return services;
        }
    }
}
