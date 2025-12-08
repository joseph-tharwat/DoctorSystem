using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Extension
{
    public static class HandlersConfiguration
    {
        public static IServiceCollection InjectHandlers(this IServiceCollection services)
        {
            services.Scan(scan =>
            {
                scan.FromAssemblies(typeof(ICmdHandler<>).Assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(ICmdHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .FromAssemblies(typeof(IRqtHandler<,>).Assembly)
                .AddClasses(classes => classes.AssignableTo(typeof(IRqtHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime();
            });
            return services;
        }
    }
}
