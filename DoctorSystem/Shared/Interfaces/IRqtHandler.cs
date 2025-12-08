using DoctorSystem.Shared.Result;

namespace DoctorSystem.Shared.Interfaces;

public interface IRqtHandler<TRqt, TResult>
    where TRqt : IRqt
    where TResult : IRes
{
    public Task<Res<TResult>> Handle(TRqt rqt);
}

