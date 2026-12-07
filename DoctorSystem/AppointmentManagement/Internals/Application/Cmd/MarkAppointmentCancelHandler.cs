using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentManagement.Internals.Application.Cmd;

public class MarkAppointmentCancelHandler : ICmdHandler<MarkAppointmentCancelCmd>
{
    private readonly IAppointmentRepo repo;

    public MarkAppointmentCancelHandler(IAppointmentRepo repo)
    {
        this.repo = repo;
    }
    public async Task<Res> Handle(MarkAppointmentCancelCmd cmd, CancellationToken cancellationToken = default)
    {
        Appointment? appointment = await repo.GetAppointmentById(cmd.AppointmentId);
        if(appointment == null)
        {
            return Res.Failure(ErrorNotes.InvalidAppointmentId);
        }

        Res markCancelResult = appointment.MarkCancel();
        if(markCancelResult.IsFailure)
        {
            return markCancelResult;
        }

        await repo.SaveChanges();
        
        return markCancelResult;
    }
}
