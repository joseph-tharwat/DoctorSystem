
using DoctorSystem.Shared.Result;

namespace DoctorSystem.Shared.Interfaces;

public interface ICmdHandler<TCmd>
    where TCmd : ICmd
{
    public Task<Res> Handle(TCmd cmd, CancellationToken cancellationToken=default);
}

