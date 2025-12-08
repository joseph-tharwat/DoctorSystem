using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Rqt;

public class ShowSlotsHandler : IRqtHandler<ShowSlotRqt, SlotDto>
{
    private readonly ISlotRepo repo;

    public ShowSlotsHandler(ISlotRepo repo)
    {
        this.repo = repo;
    }

    public async Task<Res<SlotDto>> Handle(ShowSlotRqt rqt)
    {
        try
        {
            SlotDto slotDto = await repo.GetById(rqt.Id);
            return  Res<SlotDto>.Success(slotDto);
        }
        catch
        {
            return Res<SlotDto>.InternalError();
        }

    }
}
