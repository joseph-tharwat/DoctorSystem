using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure.Extension;

    public static class DbConfiguration
    {
        public static IServiceCollection InjectAppointmentDbContextSqlServer(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<AppointmentDbContext>(option => option.UseSqlServer(configuration.GetConnectionString("Appointment")));
            return services;
        }
        public static IServiceCollection InjectAppointmentRepos(this IServiceCollection services)
        {
            services.AddScoped<IAppointmentRepo, AppointmentRepo>();
            return services;
        }

    }


