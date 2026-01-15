using DoctorSystem.Auth.Shared;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Application;

public interface PatientGetway
{
    public Task<Res<string>> CreateUser(string username, string email, string password);

}
