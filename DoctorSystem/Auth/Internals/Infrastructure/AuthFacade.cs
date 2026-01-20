using DoctorSystem.Auth.Shared;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Identity;

namespace DoctorSystem.Auth.Internals.Infrastructure;

public class AuthFacade : IAuthFacade
{
    private readonly UserManager<IdentityUser> userManager;
    public AuthFacade(UserManager<IdentityUser> userManager)
    {
        this.userManager = userManager;
    }
    
    public async Task<Res<string>> CreateUser(string username, string email, string password, SystemRoles role)
    {
        var existingUser = await userManager.FindByEmailAsync(email);
        if (existingUser != null)
        {
            return Res<string>.Failure(ErrorNotes.UserAlreadyExist);
        }

        IdentityUser user = new IdentityUser()
        {
            UserName = username,
            Email = email
        };
        IdentityResult creationResult = await userManager.CreateAsync(user, password);
        if (!creationResult.Succeeded)
        {
            return Res<string>.Failure(new ErrorNote(string.Join(",", creationResult.Errors.Select(e => e.Description)), ErrorType.Validation));
        }

        IdentityResult roleResult = await userManager.AddToRoleAsync(user, role.ToString());
        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);
            return Res<string>.InternalError();
            //the errors need to be logged
            //return Res<string>.Failure(new ErrorNote(string.Join(",", roleResult.Errors.Select(e=>e.Description)) , ErrorType.Conflict));
        }

        return Res<string>.Success(user.Id);
    }

    public async Task<Res> DeleteUser(string id)
    {
        IdentityUser? user = await userManager.FindByIdAsync(id);
        if(user == null)
        {
            return Res.Failure(ErrorNotes.UserNotExist);
        }

        var deleteResult = await userManager.DeleteAsync(user);
        if(!deleteResult.Succeeded)
        {
            Res.InternalError();
        }
        return Res.Success();
    }

    public void Login()
    {
        throw new NotImplementedException();
    }
}
