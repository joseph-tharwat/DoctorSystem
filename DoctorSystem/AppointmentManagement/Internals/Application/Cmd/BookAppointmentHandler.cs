using DoctorSystem.AppointmentBooking.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Application.Cmd;

public class BookAppointmentHandler : ICmdHandler<BookAppointmentCmd>
{
    private readonly IAppointmentGetway appointmentGetway;
    private readonly IAppointmentRepo repo;

    public BookAppointmentHandler(IAppointmentGetway appointmentGetway, IAppointmentRepo repo)
    {
        this.appointmentGetway = appointmentGetway;
        this.repo = repo;
    }
    public async Task<Res> Handle(BookAppointmentCmd cmd, CancellationToken cancellationToken = default)
    {
        Res<bool> isPatientExestResult = await appointmentGetway.PatientIsExist(cmd.patientId);
        if (isPatientExestResult.IsFailure)
        {
            return isPatientExestResult;
        }

        Res<bool> isAppointmentAvailableResult = await appointmentGetway.AppointmentIsAvailable(cmd.slotId);
        if (isAppointmentAvailableResult.IsFailure)
        {
            return Res.Failure(isAppointmentAvailableResult.ErrorNotes);
        }
        
        Res<Appointment> appointmentResult = Appointment.Create(cmd.slotId, cmd.patientId);
        if(appointmentResult.IsFailure)
        {
            return Res.Failure(appointmentResult.ErrorNotes);
        }

        await repo.AddAppointment(appointmentResult.Data!);
        try
        {
            await repo.SaveChanges();

            Res reserveResult = await appointmentGetway.ReserveAppointment(cmd.slotId);
            if (reserveResult.IsFailure)
            {
                await repo.DeleteAppointment(appointmentResult.Data!);
                await repo.SaveChanges();
                return reserveResult;
            }

            return Res.Success();
        }
        catch
        {
            await repo.DeleteAppointment(appointmentResult.Data!);
            await repo.SaveChanges();
            return Res.InternalError();
        }
    }
}
