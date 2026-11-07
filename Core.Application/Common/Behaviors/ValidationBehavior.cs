namespace Core.Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next(cancellationToken);

        var context = new ValidationContext<TRequest>(request);
        var results = await Task.WhenAll(
            validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = results.SelectMany(r => r.Errors).Where(f => f is not null).ToList();
        if (failures.Count == 0)
            return await next(cancellationToken);

        var errors = failures
            .GroupBy(f => f.PropertyName, f => f.ErrorMessage)
            .ToDictionary(g => g.Key, g => g.ToArray());

        var error = Error.Validation(
            $"{typeof(TRequest).Name}.Validation",
            "یک یا چند خطای اعتبارسنجی رخ داده است.",
            errors);

        return (TResponse)CreateFailure(error);
    }

    private static object CreateFailure(Error error)
    {
        // Result غیرجنریک
        if (typeof(TResponse) == typeof(Result))
            return Result.Failure(error);

        // Result<T>: متد Failure<T> را برای نوع T صدا می‌زنیم
        var valueType = typeof(TResponse).GetGenericArguments()[0];
        return typeof(Result)
            .GetMethods()
            .First(m => m is { Name: nameof(Result.Failure), IsGenericMethod: true })
            .MakeGenericMethod(valueType)
            .Invoke(null, [error])!;
    }
}