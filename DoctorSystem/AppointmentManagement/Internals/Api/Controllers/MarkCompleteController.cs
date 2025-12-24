using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentManagement.Internals.Application.Cmd;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.AppointmentManagement.Internals.Api.Controllers
{
    [Route("api/[action]")]
    [ApiController]
    public class MarkCompleteController : ControllerBase
    {
        private readonly ICmdHandler<MarkAppointmentCompleteCmd> handler;

        public MarkCompleteController(ICmdHandler<MarkAppointmentCompleteCmd> handler)
        {
            this.handler = handler;
        }

        [HttpPost("Appointments/mark-complete/{AppointmentId}")]
        public async Task<IActionResult> MarkComplete(Guid AppointmentId)
        {
            MarkAppointmentCompleteCmd cmd = Mapper.ToMarkCompleteCmd(AppointmentId);
            Res result = await handler.Handle(cmd);
            return StatusCode(result.ToStatusCode(), result);
        }
    }
}
