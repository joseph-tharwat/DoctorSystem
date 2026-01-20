using DoctorSystem.Shared.Result;

namespace DoctorSystem.Auth.Shared;

public interface IAuthFacade
{
    public Task<Res<string>> CreateUser(string username, string email, string password, SystemRoles role);
    public void Login();
    public Task<Res> DeleteUser(string id);

}
