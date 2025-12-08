using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Internals.Application.Rqt;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShowSlotController : ControllerBase
    {
        private readonly IRqtHandler<ShowSlotRqt, SlotDto> handler;

        public ShowSlotController(IRqtHandler<ShowSlotRqt, SlotDto> handler)
        {
            this.handler = handler;
        }

        [HttpGet("{slotId}")]
        public async Task<IActionResult> Slots(Guid slotId)
        {
            try
            {
                ShowSlotRqt rqt = Mapper.ToShowSlotRqt(slotId);
                Res<SlotDto> result = await handler.Handle(rqt);
                return StatusCode(result.ToStatusCode(), result);
            }
            catch 
            {
                var res = Res.InternalError();
                return StatusCode(res.ToStatusCode(), res);
            }
        }
    }
}
