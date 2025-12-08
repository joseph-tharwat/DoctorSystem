namespace DoctorSystem.Shared.Result;

public enum ErrorType
{
    Validation,
    NotFound,
    Conflict,
    DomainRuleViolation,
    Unauthorized,
    Forbidden,
    Unexpected,
    InternalServerError
}
