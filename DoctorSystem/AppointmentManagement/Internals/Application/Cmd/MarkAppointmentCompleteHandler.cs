using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentManagement.Internals.Application.Cmd;

public class MarkAppointmentCompleteHandler : ICmdHandler<MarkAppointmentCompleteCmd>
{
    private readonly IAppointmentRepo repo;

    public MarkAppointmentCompleteHandler(IAppointmentRepo repo)
    {
        this.repo = repo;
    }
    public async Task<Res> Handle(MarkAppointmentCompleteCmd cmd, CancellationToken cancellationToken = default)
    {
        Appointment? appointment = await repo.GetAppointmentById(cmd.AppointmentId);
        if(appointment == null)
        {
            return Res.Failure(ErrorNotes.InvalidAppointmentId);
        }

        Res markCompleteResult = appointment.MarkComplete();
        if(markCompleteResult.IsFailure)
        {
            return markCompleteResult;
        }

        await repo.SaveChanges();
        
        return markCompleteResult;
    }
}
