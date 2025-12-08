using System.Text.Json.Serialization;

namespace DoctorSystem.Shared.Result;

public class Res
{
    public bool IsSuccess { get; }
    [JsonIgnore]
    public bool IsFailure => !IsSuccess;
    public ErrorNote ErrorNotes { get; }
    public SuccessNote SuccessNotes { get; }
    public Res(bool isSuccess, SuccessNote successNote, ErrorNote errors)
    {
        IsSuccess= isSuccess;
        ErrorNotes = errors;  
        SuccessNotes = successNote; 
    }
    public static Res Success(SuccessNote successNote=null)
    {
        if (successNote == null)
        {
            successNote = new SuccessNote("Successfully", SuccessType.Ok);
        }
        return new Res(true, successNote, null);
    }
    public static Res Failure(ErrorNote errors = null)
    {
        if (errors == null)
        {
            errors = new ErrorNote("Internal error", ErrorType.InternalServerError);
        }
        return new Res(false, null, errors);
    }

    public static Res InternalError()
    {
        ErrorNote errors = new ErrorNote("Internal error", ErrorType.InternalServerError);

        return new Res(false, null, errors);
    }
    public int ToStatusCode()
    {
        if(IsSuccess)
        {
            return SuccessNotes.Type switch
            {
                SuccessType.Ok => StatusCodes.Status200OK,
                SuccessType.Created => StatusCodes.Status201Created,
                SuccessType.NoContent => StatusCodes.Status204NoContent,
                SuccessType.Accepted => StatusCodes.Status202Accepted,
                _ => StatusCodes.Status200OK
            };
        }
        else
        {
            return ErrorNotes.Type switch
            {
                ErrorType.Validation => StatusCodes.Status400BadRequest,
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Conflict => StatusCodes.Status409Conflict,
                ErrorType.DomainRuleViolation => StatusCodes.Status422UnprocessableEntity,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
                ErrorType.InternalServerError=> StatusCodes.Status500InternalServerError,
                _ => StatusCodes.Status500InternalServerError
            };
        }
    }
    
}

