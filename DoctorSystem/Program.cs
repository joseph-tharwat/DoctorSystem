using DoctorSystem.AppointmentBooking.Internals.Infrastructure.Extension;
using DoctorSystem.DoctorAvailability.Internals.Application.Extension;
using DoctorSystem.DoctorAvailability.Internals.Infrastructure.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.InjectHandlers();

builder.Services.InjectAvailabilityDbContextSqlServer(builder.Configuration);
builder.Services.InjectAvailabilityRepos();
builder.Services.InjectSlotFacade();

builder.Services.InjectAppointmentDbContextSqlServer(builder.Configuration);
builder.Services.InjectAppointmentRepos();
builder.Services.InjectAppointmentGetway();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
