using DoctorSystem.Auth.Shared;
using DoctorSystem.PatientManagement.Internals.Application;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Infrastructure;

public class PatientGetway : IPatientGetway
{
    private readonly IAuthFacade authFacade;

    public PatientGetway(IAuthFacade authFacade)
    {
        this.authFacade = authFacade;
    }

    public async Task<Res<string>> CreateUser(string username, string email, string password)
    {
        var createResult = await authFacade.CreateUser(username, email, password, SystemRoles.Patient);
        return createResult;
    }

    public async Task<Res> DeleteUser(string id)
    {
        var deleteResult = await authFacade.DeleteUser(id);
        return deleteResult;
    }
}
