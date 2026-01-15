
using DoctorSystem.Shared.Result;

namespace DoctorSystem.Auth;

public class ErrorNotes
{
    public static ErrorNote UserAlreadyExist => new ErrorNote("User already exist", ErrorType.DomainRuleViolation);
}
