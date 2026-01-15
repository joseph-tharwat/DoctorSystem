using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DoctorSystem.Auth.Internals.Infrastructure.Db;

public class AuthContext: IdentityDbContext<IdentityUser>
{
    public AuthContext()
    {
        
    }
    public AuthContext(DbContextOptions<AuthContext> options):base(options) 
    {

    }

}
