

using DoctorSystem.Auth.Internals.Infrastructure.Db;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Auth.Internals.Infrastructure.Extensions;

public static class DbConfiguration
{
    public static IServiceCollection InjectAuthDbContextSqlServer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AuthContext>(option => option.UseSqlServer(configuration.GetConnectionString("Auth")));
        return services;
    }

}
