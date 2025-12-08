namespace DoctorSystem.Shared.Result;

public class ErrorNote
{
    public ErrorType Type { get; }
    public string Message {  get;}
    public ErrorNote(string msg, ErrorType type)
    {
        Message = msg;
        Type = type;
    }
   

}