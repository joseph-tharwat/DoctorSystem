using DoctorSystem.AppointmentBooking.Internals.Application;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure.Extension;

    public static class GetwayConfiguration
    {
        public static IServiceCollection InjectAppointmentGetway(this IServiceCollection services)
        {
            services.AddScoped<IAppointmentGetway, AppointmentGetway>();
            return services;
        }
    }
