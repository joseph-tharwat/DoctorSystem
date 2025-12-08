namespace DoctorSystem.Shared.Result;

public class SuccessNote
{
    public SuccessType Type { get; }
    public string Message { get; }
    public SuccessNote(string msg, SuccessType type)
    {
        Message = msg;
        Type = type;
    }

}
