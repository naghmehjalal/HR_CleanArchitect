using Core.Application.Common.Enums;
namespace Core.Application.Common.Results;
public sealed record Error
{
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.None);
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }

    // برای خطاهای اعتبارسنجی: نام فیلد ← لیست پیام‌ها
    public IReadOnlyDictionary<string, string[]>? ValidationErrors { get; }

    private Error(string code, string message, ErrorType type,
        IReadOnlyDictionary<string, string[]>? validationErrors = null)
    {
        Code = code;
        Message = message;
        Type = type;
        ValidationErrors = validationErrors;
    }

    public static Error Validation(string code, string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
        => new(code, message, ErrorType.Validation, errors);

    public static Error NotFound(string code, string message)
        => new(code, message, ErrorType.NotFound);

    public static Error NotFoundById(string entityName, object id)
        => new($"{entityName}.NotFound", $"{entityName} با شناسه‌ی {id} یافت نشد.", ErrorType.NotFound);

    public static Error Conflict(string code, string message)
        => new(code, message, ErrorType.Conflict);

    public static Error Forbidden(string code, string message)
        => new(code, message, ErrorType.Forbidden);

    public static Error Cancelled(string code, string message)
        => new(code, message, ErrorType.Cancelled);

    public static Error Unexpected(string code, string message)
        => new(code, message, ErrorType.Unexpected);
    public static Error Unauthorized(string code, string message)
    => new(code, message, ErrorType.Unauthorized);
}