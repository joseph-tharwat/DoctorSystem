
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Domain;

public class ErrorNotes
{
    public static ErrorNote SlotNotExist => new ErrorNote("Slot not exist.",ErrorType.NotFound);
    public static ErrorNote NoSlotsFound => new ErrorNote("There are no slots.",ErrorType.NotFound);
    public static ErrorNote InternalError => new ErrorNote("Can not add slot.",ErrorType.InternalServerError);
    public static ErrorNote DateIsInThePast => new ErrorNote("The date is in the past.", ErrorType.DomainRuleViolation);

    public static ErrorNote AlreadyReserved => new ErrorNote("This slot is already reserved.", ErrorType.DomainRuleViolation);
}
