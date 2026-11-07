//namespace Core.Application.Common.Results;

//public class Result
//{
//    public bool IsSuccess { get; }
//    public bool IsFailure => !IsSuccess;
//    public Error? Error { get; }

//    protected Result(bool isSuccess, Error? error)
//    {
//        IsSuccess = isSuccess;
//        Error = error;
//    }

//    public static Result Success()
//        => new(true, null);

//    public static Result Failure(Error error)
//        => new(false, error);
//}

////----------------
//public class Result<T> : Result
//{
//    public T? Value { get; }
//    protected Result(bool isSuccess, T? value, Error? error)
//        : base(isSuccess, error)
//    {
//        Value = value;
//    }

//    public static Result<T> Success(T value)
//        => new(true, value, null);

//    public static new Result<T> Failure(Error error)
//        => new(false, default, error);
//}

using Core.Application.Common.Enums;

namespace Core.Application.Common.Results;

public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }

    protected Result(bool isSuccess, Error error)
    {
        if (isSuccess && error != Error.None)
            throw new InvalidOperationException("نتیجه‌ی موفق نمی‌تواند خطا داشته باشد.");
        if (!isSuccess && error == Error.None)
            throw new InvalidOperationException("نتیجه‌ی ناموفق باید خطا داشته باشد.");

        IsSuccess = isSuccess;
        Error = error;
    }

    public static Result Success() => new(true, Error.None);
    public static Result Failure(Error error) => new(false, error);

    // سبک جنریک روی کلاس پایه: Result.Success(value) و Result.Failure<T>(error)
    public static Result<T> Success<T>(T value) => new(value, true, Error.None);
    public static Result<T> Failure<T>(Error error) => new(default, false, error);
}
public class Result<T> : Result
{
    private readonly T? _value;

    internal Result(T? value, bool isSuccess, Error error)
        : base(isSuccess, error)
    {
        _value = value;
    }

    public T Value => IsSuccess
        ? _value!
        : throw new InvalidOperationException("به Value نتیجه‌ی ناموفق نمی‌توان دسترسی داشت.");

    // سبک صریح: Result<T>.Success(value) و Result<T>.Failure(error)
    public static Result<T> Success(T value) => new(value, true, Error.None);
    public static new Result<T> Failure(Error error) => new(default, false, error);

    // سبک ضمنی: return value;  و  return error;
    public static implicit operator Result<T>(T value) => Success(value);
    public static implicit operator Result<T>(Error error) => Failure(error);
}