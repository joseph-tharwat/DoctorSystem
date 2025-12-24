using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.DoctorAvailability.Shared;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.AppointmentBooking.Internals.Infrastructure;

public class AppointmentGetway : IAppointmentGetway
{
    private readonly IAvailabilityFacade slotFacade;

    public AppointmentGetway(IAvailabilityFacade slotFacade)
    {
        this.slotFacade = slotFacade;
    }
    public Task<List<SlotExt>> GetAvailableAppointments()
    {
        return slotFacade.GetAvailableSlots();
    }

    public async Task<Res<bool>> AppointmentIsAvailable(Guid SlotId)
    {
        return await slotFacade.SlotIsAvailable(SlotId);
    }

    public async Task<Res> ReserveAppointment(Guid slotId)
    {
        return await slotFacade.ReserveSlot(slotId);
    }

    public Task<Res<bool>> PatientIsExist(Guid patientId)
    {
        //waiting the facade ofthe patient module
        return Task.FromResult(Res<bool>.Success(true)) ;
    }
}
