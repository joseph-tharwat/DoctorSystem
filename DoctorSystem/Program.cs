using DoctorSystem.AppointmentBooking.Internals.Infrastructure.Extension;
using DoctorSystem.Auth.Internals.Infrastructure.Db;
using DoctorSystem.Auth.Internals.Infrastructure.Extensions;
using DoctorSystem.DoctorAvailability.Internals.Application.Extension;
using DoctorSystem.DoctorAvailability.Internals.Infrastructure.Extension;
using DoctorSystem.PatientManagement.Internals.Infrastructure.Extensions;
using DoctorSystem.Shared;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.InjectHandlers();
builder.Services.AddScoped<GlobalExceptionMiddleware>();

builder.Services.InjectAvailabilityDbContextSqlServer(builder.Configuration);
builder.Services.InjectAvailabilityRepos();
builder.Services.InjectSlotFacade();

builder.Services.InjectAppointmentDbContextSqlServer(builder.Configuration);
builder.Services.InjectAppointmentRepos();
builder.Services.InjectAppointmentGetway();

builder.Services.InjectAuthDbContextSqlServer(builder.Configuration);
builder.Services.InjectAuthFacade();

builder.Services.InjectPatientDbContextSqlServer(builder.Configuration);
builder.Services.InjectPatientGetway();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

WebApplication app = builder.Build();

SeedingData.SeedDb(app);

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
