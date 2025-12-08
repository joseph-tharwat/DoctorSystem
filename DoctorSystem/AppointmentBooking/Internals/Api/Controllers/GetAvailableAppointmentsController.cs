using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.AppointmentBooking.Internals.Application.Rqt;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.AppointmentBooking.Internals.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GetAvailableAppointmentsController : ControllerBase
    {
        private readonly  IRqtHandler<GetAvailableAppointmentsRqt, AllAvailableAppointmentsDto> handler;
        public GetAvailableAppointmentsController(IRqtHandler<GetAvailableAppointmentsRqt, AllAvailableAppointmentsDto> handler)
        {
            this.handler = handler;
        }

        [HttpGet]
        public async Task<IActionResult> AvailableAppointments()
        {
            try
            {
                Res<AllAvailableAppointmentsDto> result = await handler.Handle(null);
                return StatusCode(result.ToStatusCode(), result);
            }
            catch
            {
                var result = Res.InternalError();
                return StatusCode(result.ToStatusCode(), result);
            }
        }
    }
}
