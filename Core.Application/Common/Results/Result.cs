using Core.Application.Common.Enums;

namespace Core.Application.Common.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error? Error { get; }

    protected Result(bool isSuccess, Error? error)
    {
        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success()
        => new(true, null);

    public static Result Failure(Error error)
        => new(false, error);
}

//----------------
public class Result<T> : Result
{
    public T? Value { get; }
    protected Result(bool isSuccess, T? value, Error? error)
        : base(isSuccess, error)
    {
        Value = value;
    }

    public static Result<T> Success(T value)
        => new(true, value, null);

    public static new Result<T> Failure(Error error)
        => new(false, default, error);
}


//private static IActionResult MapError(Error error)
//    {
//        return error.Type switch
//        {
//            ErrorType.Validation => new BadRequestObjectResult(error),
//            ErrorType.NotFound => new NotFoundObjectResult(error),
//            ErrorType.Conflict => new ConflictObjectResult(error),
//            ErrorType.Forbidden => new ForbidResult(),
//            _ => new ObjectResult(error) { StatusCode = 500 }
//        };
//    }


//var result = await _mediator.Send(command);

//if (result.IsFailure)
//    return MapError(result.Error!);

//return Ok(result.Value);
