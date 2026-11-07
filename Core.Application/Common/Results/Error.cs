//using Core.Application.Common.Enums;
//using FluentValidation.Results;
//namespace Core.Application.Common.Results;
//public sealed class Error
//{
//    public string Code { get; }
//    public string Message { get; }
//    public ErrorType Type { get; }

//    private Error(string code, string message, ErrorType type)
//    {
//        Code = code;
//        Message = message;
//        Type = type;
//    }

//    public static Error Validation(string code, ValidationResult validationResult)
//    {
//        var message = string.Join(
//            Environment.NewLine,
//            validationResult.Errors.Select(e => e.ErrorMessage)
//        );

//        return new Error(code, message, ErrorType.Validation);
//    }
//    public static Error NotFound(string code, string message)
//        => new(code, message, ErrorType.NotFound);
//    public static Error NotFound(string name, object id)
//    => new($"{name}.NotFound",$"{name} ({id}) was not found", ErrorType.NotFound);

//    public static Error Conflict(string code, string message)
//        => new(code, message, ErrorType.Conflict);
//    public static Error Forbidden(string code, string message)
//        => new(code, message, ErrorType.Forbidden);
//    public static Error Cancel(string code, string message)
//           => new(code, message, ErrorType.Cancelled);
//    public static Error Unexpected(string code, string message)
//              => new(code, message, ErrorType.Unexpected);
//}

using Core.Application.Common.Enums;
using Core.Application.Common.Results;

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

    public static Error NotFound(string entityName, object id)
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