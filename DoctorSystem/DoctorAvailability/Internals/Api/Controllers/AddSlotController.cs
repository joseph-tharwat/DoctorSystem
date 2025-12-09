using DoctorSystem.DoctorAvailability.Internals.Application;
using DoctorSystem.DoctorAvailability.Internals.Application.Cmd;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Controllers;

[Route("api/[action]")]
[ApiController]
public class AddSlotController : ControllerBase
{
    private readonly ICmdHandler<AddSlotCmd> handler;

    public AddSlotController(ICmdHandler<AddSlotCmd> handler)
    {
        this.handler = handler;
    }

    [HttpPost]
    public async Task<IActionResult> Slot(DateTime date)
    {
        AddSlotCmd cmd = Mapper.ToAddSlotCmd(date);
        Res result = await handler.Handle(cmd);
        return StatusCode(result.ToStatusCode(), result);
    }
}
