using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.AppointmentBooking.Internals.Domain;
using DoctorSystem.DoctorAvailability.Shared;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Application.Rqt;

public class GtetAvailableAppointmentsHandler : IRqtHandler<GetAvailableAppointmentsRqt, AllAvailableAppointmentsDto>
{
    private readonly IAppointmentGetway appointmentGetway;

    public GtetAvailableAppointmentsHandler(IAppointmentGetway appointmentGetway)
    {
        this.appointmentGetway = appointmentGetway;
    }
    public async Task<Res<AllAvailableAppointmentsDto>> Handle(GetAvailableAppointmentsRqt rqt)
    {
        try
        {
            List<SlotExt> appintmentsExt = await appointmentGetway.GetAvailableAppointments();
            if(appintmentsExt.Count==0)
            {
                return Res<AllAvailableAppointmentsDto>.Failure(ErrorNotes.NoAvailableAppointmentsFound);
            }
            List<AvailableAppointmentDto> listDto = appintmentsExt.Select(Mapper.SlotExtToAvailableAppointmentDto().Compile()).ToList();
            AllAvailableAppointmentsDto result = new AllAvailableAppointmentsDto(listDto);
            return Res<AllAvailableAppointmentsDto>.Success(result);
        }
        catch
        {
            return Res<AllAvailableAppointmentsDto>.InternalError();
        }
        
    }
}
