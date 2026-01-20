using DoctorSystem.Auth.Shared;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Application;

public interface IPatientGetway
{
    //return id of the created user
    public Task<Res<string>> CreateUser(string username, string email, string password);
    public Task<Res> DeleteUser(string id);
}
