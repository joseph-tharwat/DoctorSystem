using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Application.Rqt;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.DoctorAvailability.Internals.Api.Controllers;

[Route("api/[action]")]
[ApiController]
public class ShowAllSlotsController : ControllerBase
{
    private readonly IRqtHandler<ShowAllSlotsRqt, AllSlotsDto> handler;

    public ShowAllSlotsController(IRqtHandler<ShowAllSlotsRqt, AllSlotsDto> handler)
    {
        this.handler = handler;
    }

    [HttpGet]
    public async Task<IActionResult> Slots()
    {
        Res<AllSlotsDto> result = await handler.Handle(new ShowAllSlotsRqt());
        return StatusCode(result.ToStatusCode(), result);
    }
}
