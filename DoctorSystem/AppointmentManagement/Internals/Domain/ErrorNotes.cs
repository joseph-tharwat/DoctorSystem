using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Domain;

public static class ErrorNotes
{
    public static ErrorNote NoAvailableAppointmentsFound => new ErrorNote("There are no Available appointments.", ErrorType.NotFound);

    public static ErrorNote InvalidSlotId => new ErrorNote("Invalid slot id.", ErrorType.DomainRuleViolation);

    public static ErrorNote AlreadyCompletedCantCancel => new ErrorNote("The appointment has already been completed can not cancel it.", ErrorType.DomainRuleViolation);
    public static ErrorNote AlreadyCanceled => new ErrorNote("The appointment has beed already canceled.", ErrorType.DomainRuleViolation);

    public static ErrorNote AlreadyCompleted => new ErrorNote("The appointment has beed already completed.", ErrorType.DomainRuleViolation);
    public static ErrorNote AlreadyCanceledCantComplete => new ErrorNote("The appointment has already been canceled can not complete it.", ErrorType.DomainRuleViolation);

    public static ErrorNote InvalidAppointmentId => new ErrorNote("Invalid appointment id.", ErrorType.NotFound);

}
