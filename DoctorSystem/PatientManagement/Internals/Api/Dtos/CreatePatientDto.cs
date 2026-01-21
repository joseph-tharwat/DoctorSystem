namespace DoctorSystem.PatientManagement.Internals.Api.Dtos;

public class CreatePatientDto
{
    public string Username { get; }
    public string Email { get; }
    public string Password { get; }
    public int Age { get; }


    public CreatePatientDto(string username, string email, string password, int age)
    {
        Username = username;
        Email = email;
        Password = password;
        Age = age;
    }

    
}
