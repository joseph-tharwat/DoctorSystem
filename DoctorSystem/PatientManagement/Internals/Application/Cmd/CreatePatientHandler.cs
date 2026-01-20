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

        Res<Patient> patientResult = Patient.Create(Guid.Parse(creationResult.Data!), cmd.Username, cmd.Age);
        if (patientResult.IsFailure)
        {
            await getway.DeleteUser(creationResult.Data!);
        }

        //presist the new patient
        
        throw new NotImplementedException();
    }
}
