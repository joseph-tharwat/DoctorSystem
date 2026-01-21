using DoctorSystem.PatientManagement.Internals.Api.Dtos;
using DoctorSystem.PatientManagement.Internals.Application.Cmd;

namespace DoctorSystem.PatientManagement.Internals.Application;

public static class Mapper
{
    public static CreatePatientCmd ToCreatePatientCmd(CreatePatientDto patientDto)
    {
        return new CreatePatientCmd(patientDto.Username, patientDto.Email, patientDto.Password, patientDto.Age);
    }
}
