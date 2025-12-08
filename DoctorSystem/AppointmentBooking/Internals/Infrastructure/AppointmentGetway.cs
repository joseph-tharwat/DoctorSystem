using DoctorSystem.AppointmentBooking.Internals.Application;
using DoctorSystem.DoctorAvailability.Shared;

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
}
