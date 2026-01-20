
using DoctorSystem.Shared.Result;

namespace DoctorSystem.Auth;

public class ErrorNotes
{
    public static ErrorNote UserAlreadyExist => new ErrorNote("User already exist", ErrorType.DomainRuleViolation);

    public static ErrorNote? UserNotExist => new ErrorNote("User not exist", ErrorType.DomainRuleViolation);
}
