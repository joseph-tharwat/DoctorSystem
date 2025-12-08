using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.AppointmentBooking.Internals.Infrastructure;
using DoctorSystem.DoctorAvailability.Internals.Application.Extension;
using DoctorSystem.DoctorAvailability.Internals.Infrastructure.Extension;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.InjectHandlers();
builder.Services.InjectDbContextSqlServer(builder.Configuration);
builder.Services.InjectSlotFacade();
builder.Services.InjectAvailabilityRepos();

builder.Services.AddScoped<IAppointmentGetway, AppointmentGetway>();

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
