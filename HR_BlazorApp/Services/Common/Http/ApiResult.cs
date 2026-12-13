namespace HR_BlazorApp.Services.Common;
public record ApiError(
    int Status,
    string Title,
    string? Detail,
    IDictionary<string, string[]>? Errors,
    string? TraceId);

public class ApiResult
{
    public ApiError? Error { get; init; }
    public bool IsSuccess => Error is null;

    public static ApiResult Ok() => new();
    public static ApiResult Fail(ApiError error) => new() { Error = error };
}

public class ApiResult<T> : ApiResult
{
    public T? Value { get; init; }

    public static ApiResult<T> Ok(T value) => new() { Value = value };
    public static new ApiResult<T> Fail(ApiError error) => new() { Error = error };
}