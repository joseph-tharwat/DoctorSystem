using DoctorSystem.Shared.Result;

namespace DoctorSystem.DoctorAvailability.Internals.Domain;

public class Slot
{
    public Guid Id { get; private set; }
    public DateTime Date {  get; private set; }
    public bool IsReserved { get; private set; }
    public bool IsDeleted { get; private set; }

    private Slot() { }
    private Slot(DateTime date)
    {
        Id = new Guid();
        Date = date;
        IsReserved = false;
        IsDeleted = false;
    }
    public static Res<Slot> Create(DateTime date)
    {
        if (date <= DateTime.Now)
        {
            return Res<Slot>.Failure(ErrorNotes.DateIsInThePast);
        }
        return Res<Slot>.Success(new Slot(date));
    }

    public Res Reserve()
    {
        if (IsReserved)
            return Res.Failure(ErrorNotes.AlreadyReserved);

        IsReserved = true;
        return Res.Success();

    }
}
