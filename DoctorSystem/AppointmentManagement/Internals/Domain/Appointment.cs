using DoctorSystem.AppointmentManagement.Internals.Domain;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Domain;

public class Appointment
{
    public Guid Id { get; private set; }
    public Guid SlotId { get; private set; }
    public Guid PatientId { get; private set; }
    public AppointmentStatus Status {get; private set; } 
    private Appointment()
    {
        
    }
    private Appointment(Guid slotId, Guid patientId)
    {
        SlotId=slotId;
        PatientId=patientId;
        Status = AppointmentStatus.Booked;
    }

    public static Res<Appointment> Create(Guid slotId, Guid patientId)
    {
        return  Res<Appointment>.Success(new Appointment(slotId, patientId));
    }

    public Res MarkCancel()
    {
        if (Status == AppointmentStatus.Canceled)
        {
            return Res.Failure(ErrorNotes.AlreadyCanceled);
        }
        else if (Status == AppointmentStatus.Completed)
        {
            return Res.Failure(ErrorNotes.AlreadyCompletedCantCancel);
        }

        Status = AppointmentStatus.Canceled;
        return Res.Success();
    }

    public Res MarkComplete()
    {
        if (Status == AppointmentStatus.Canceled)
        {
            return Res.Failure(ErrorNotes.AlreadyCanceledCantComplete);
        }
        else if (Status == AppointmentStatus.Completed)
        {
            return Res.Failure(ErrorNotes.AlreadyCompleted);
        }

        Status = AppointmentStatus.Completed;
        return Res.Success();
    }

}
