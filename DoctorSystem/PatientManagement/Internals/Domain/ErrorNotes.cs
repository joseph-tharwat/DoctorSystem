
using DoctorSystem.Shared.Result;

namespace DoctorSystem.PatientManagement;

public class ErrorNotes
{
    public static ErrorNote NameIsNull => new ErrorNote("patient name is null or empty", ErrorType.DomainRuleViolation);

    public static ErrorNote? InvalidAge => new ErrorNote("Invalid age", ErrorType.DomainRuleViolation);
}
