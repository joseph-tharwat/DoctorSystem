
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Domain;

public class ErrorNotes
{
    public static ErrorNote SlotNotExist => new ErrorNote("Slot not exist",ErrorType.NotFound);
    public static ErrorNote InternalError => new ErrorNote("Can not add slot",ErrorType.InternalServerError);
}
