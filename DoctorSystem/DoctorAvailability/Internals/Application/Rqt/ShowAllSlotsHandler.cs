using DoctorSystem.DoctorAvailability.Internals.Api.Dtos;
using DoctorSystem.DoctorAvailability.Internals.Domain;
using DoctorSystem.Shared.Interfaces;
using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Application.Rqt
{
    public class ShowAllSlotsHandler : IRqtHandler<ShowAllSlotsRqt, AllSlotsDto>
    {

        private readonly ISlotRepo repo;

        public ShowAllSlotsHandler(ISlotRepo repo)
        {
            this.repo = repo;
        }

        public async Task<Res<AllSlotsDto>> Handle(ShowAllSlotsRqt rqt)
        {
            try
            {
                AllSlotsDto slotsDto = await repo.GetSlots();
                if (slotsDto == null)
                {
                    return Res<AllSlotsDto>.Failure(ErrorNotes.SlotNotExist);
                }
                return Res<AllSlotsDto>.Success(slotsDto);
            }
            catch
            {
                return Res<AllSlotsDto>.InternalError();
            }
        }
    }
}
