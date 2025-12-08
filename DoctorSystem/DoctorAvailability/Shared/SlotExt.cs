
namespace DoctorSystem.DoctorAvailability.Shared;

public class SlotExt
{
    public Guid Id { get; set; }
    public DateTime Date {  get; set; }
    public SlotExt(Guid id, DateTime date)
    {
        Id = id;
        Date = date; 
    }
}
