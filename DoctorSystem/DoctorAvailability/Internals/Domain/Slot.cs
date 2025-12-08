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
    public static Slot Create(DateTime date)
    {
        return new Slot(date);
    }
}
