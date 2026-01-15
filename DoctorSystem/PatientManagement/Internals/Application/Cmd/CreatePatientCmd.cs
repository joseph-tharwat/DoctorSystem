using DoctorSystem.Auth.Shared;
using DoctorSystem.Shared.Interfaces;

namespace DoctorSystem.PatientManagement.Internals.Application.Cmd;

public class CreatePatientCmd:ICmd
{
    public string Username { get; }
    public string Email { get; }
    public string Password { get; }
    public int Age { get; }

    public CreatePatientCmd(string username, string email, string password, int age)
    {
        this.Username = username;
        this.Email = email;
        this.Password = password;
        this.Age = age;
    }
}
