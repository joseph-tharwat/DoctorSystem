using DoctorSystem.PatientManagement.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Application.Cmd;

public class CreatePatientHandler : ICmdHandler<CreatePatientCmd>
{
    private readonly PatientGetway getway;

    public CreatePatientHandler(PatientGetway getway)
    {
        this.getway = getway;
    }
    public async Task<Res> Handle(CreatePatientCmd cmd)
    {
        Res<string> creationResult = await getway.CreateUser(cmd.Username, cmd.Email, cmd.Password);
        if (creationResult.IsFailure)
        {
            return creationResult;
        }

        Res<Patient> patient = Patient.Create(new Guid(), cmd.Username, cmd.Age);

        throw new NotImplementedException();
    }
}
