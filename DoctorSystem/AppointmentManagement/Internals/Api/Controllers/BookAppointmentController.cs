using DoctorSystem.AppointmentBooking.Internals.Api.Dtos;
using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Application.Cmd;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.AppointmentBooking.Internals.Api.Controllers;

[Route("api/[action]")]
[ApiController]
public class BookAppointmentController : ControllerBase
{
    private readonly ICmdHandler<BookAppointmentCmd> handler;

    public BookAppointmentController(ICmdHandler<BookAppointmentCmd> handler)
    {
        this.handler = handler;
    }

    [HttpPost]
    public async Task<IActionResult> Appointment(BookAppointmentDto appointmentDto)
    {
        BookAppointmentCmd cmd = Mapper.AppointmentDtoToAppointmentCmd(appointmentDto);
        Res result = await handler.Handle(cmd);
        return StatusCode(result.ToStatusCode(), result);
    }

}
