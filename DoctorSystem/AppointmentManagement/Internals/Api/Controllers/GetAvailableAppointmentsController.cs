using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.AppointmentBooking.Internals.Application.Rqt;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.AppointmentBooking.Internals.Api.Controllers;

[Route("api/[action]")]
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
        Res<AllAvailableAppointmentsDto> result = await handler.Handle(new GetAvailableAppointmentsRqt());//no object needed in this request
        return StatusCode(result.ToStatusCode(), result);
    }
}
