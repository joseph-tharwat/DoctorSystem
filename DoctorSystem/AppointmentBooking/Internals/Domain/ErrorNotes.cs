using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Domain;

public static class ErrorNotes
{
    public static ErrorNote NoAvailableAppointmentsFound => new ErrorNote("There are no Available appointments.", ErrorType.NotFound);

    public static ErrorNote InvalidSlotId => new ErrorNote("Invalid slot id.", ErrorType.DomainRuleViolation);
}
