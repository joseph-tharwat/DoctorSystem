using DoctorSystem.Auth.Shared;
using Microsoft.AspNetCore.Identity;

namespace DoctorSystem.Auth.Internals.Infrastructure.Db;

public static class SeedingData
{
    public static void SeedDb(WebApplication app)
    {
        using var scop = app.Services.CreateScope();
        RoleManager<IdentityRole>? roleManage = scop.ServiceProvider.GetService<RoleManager<IdentityRole>>();
        InitializeRoles(roleManage!).Wait();
    }

    private static async Task InitializeRoles(RoleManager<IdentityRole> roleManager)
    {
        foreach (var role in Enum.GetNames(typeof(SystemRoles)))
        {
            if(!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
