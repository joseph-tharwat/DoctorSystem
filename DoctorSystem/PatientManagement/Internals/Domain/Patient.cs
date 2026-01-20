using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement.Internals.Domain;

public class Patient
{
    public Guid Id { get; }
    public string? Name { get; }
    public int Age { get; }
    private Patient()
    {

    }
    private Patient(Guid id, string? name, int age)
    {
        Id = id;
        Name = name;
        Age = age;
    }
    
    static public  Res<Patient> Create(Guid id, string? name, int age)
    {
        if(name == null)
        {
            return Res<Patient>.Failure(ErrorNotes.NameIsNull);
        }
        if (age <= 0)
        {
            return Res<Patient>.Failure(ErrorNotes.InvalidAge);
        }

        return Res<Patient>.Success(new Patient(id, name, age));
    }
}
