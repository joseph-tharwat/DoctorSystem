using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Api.Dtos
{
    public class AllAvailableAppointmentsDto:IRes
    {
        public List<AvailableAppointmentDto> List { get; set; }
        public AllAvailableAppointmentsDto(List<AvailableAppointmentDto> list)
        {
            List= list;
        }
    }
}