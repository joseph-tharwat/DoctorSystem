using DoctorSystem.PatientManagement.Internals.Api.Dtos;
using DoctorSystem.PatientManagement.Internals.Application;
using DoctorSystem.PatientManagement.Internals.Application.Cmd;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;
using Microsoft.AspNetCore.Mvc;

namespace DoctorSystem.PatientManagement.Internals.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CreatePatientController : ControllerBase
{
    private readonly ICmdHandler<CreatePatientCmd> handler;

    public CreatePatientController(ICmdHandler<CreatePatientCmd> handler)
    {
        this.handler = handler;
    }

    [HttpPost("Patient")]
    public async Task<IActionResult> Create(CreatePatientDto patientDto, CancellationToken cancellationToken)
    {
        CreatePatientCmd cmd = Mapper.ToCreatePatientCmd(patientDto);
        Res res = await handler.Handle(cmd, cancellationToken);
        return StatusCode(res.ToStatusCode(), res);
    }

}
