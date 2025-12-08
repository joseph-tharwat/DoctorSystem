namespace DoctorSystem.Shared.Result;

public class Res<T> : Res
{
    public T Data { get; }
    private Res(bool isSuccess, T data, SuccessNote successNote ,ErrorNote errors) : base(isSuccess, successNote, errors)
    {
        Data = data;
    }
    public static Res<T> Success(T data, SuccessNote successNote=null)
    {
        if(successNote==null)
        {
            successNote = new SuccessNote("Successfully", SuccessType.Ok);
        }
        return new Res<T>(true, data, successNote, null);
    }
    public static Res<T> Failure(ErrorNote errors=null)
    {
        if (errors == null)
        {
            errors = new ErrorNote("Internal error", ErrorType.InternalServerError);
        }
        return new Res<T>(false, default, null, errors);
    }
    public static Res<T> InternalError()
    {
        ErrorNote errors = new ErrorNote("Internal error", ErrorType.InternalServerError);

        return new Res<T>(false, default, null, errors);
    }
}
