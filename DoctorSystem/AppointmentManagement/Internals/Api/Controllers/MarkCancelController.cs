using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentManagement.Internals.Application.Cmd;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.AppointmentManagement.Internals.Api.Controllers
{
    [Route("api/[action]")]
    [ApiController]
    public class MarkCancelController : ControllerBase
    {
        private readonly ICmdHandler<MarkAppointmentCancelCmd> handler;

        public MarkCancelController(ICmdHandler<MarkAppointmentCancelCmd> handler)
        {
            this.handler = handler;
        }

        [HttpPost("Appointments/Cancel/{AppointmentId}")]
        public async Task<IActionResult> MarkCancel(Guid AppointmentId)
        {
            MarkAppointmentCancelCmd cmd = Mapper.ToMarkCancelCmd(AppointmentId);
            Res result = await handler.Handle(cmd);
            return StatusCode(result.ToStatusCode(), result);
        }
    }
}
