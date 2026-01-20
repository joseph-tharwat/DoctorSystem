using DoctorSystem.PatientManagement.Internals.Domain;
using DoctorSystem.PatientManagement.Internals.Infrastructure.Db;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Application.Cmd;

public class CreatePatientHandler : ICmdHandler<CreatePatientCmd>
{
    private readonly IPatientGetway getway;
    private readonly PatientDbContext dbContext;

    public CreatePatientHandler(IPatientGetway getway, PatientDbContext dbContext)
    {
        this.getway = getway;
        this.dbContext = dbContext;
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
        
        await dbContext.AddAsync(patientResult.Data!);
        await dbContext.SaveChangesAsync();
        return Res.Success(); 
    }
}
