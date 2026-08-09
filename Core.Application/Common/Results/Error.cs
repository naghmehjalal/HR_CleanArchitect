using Core.Application.Common.Enums;
using FluentValidation.Results;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace Core.Application.Common.Results;
public sealed class Error
{
    public string Code { get; }
    public string Message { get; }
    public ErrorType Type { get; }

    private Error(string code, string message, ErrorType type)
    {
        Code = code;
        Message = message;
        Type = type;
    }
    //public static Error Validation(string code, ValidationResult validationResult)
    //{
    //   var  Errors = new List<string>();
    //    foreach (var err in validationResult.Errors)
    //    {
    //        Errors.Add(err.ErrorMessage);
    //    }
    //    string errorMessage = string.Join(Environment.NewLine, Errors);
    //    return new Error(code, errorMessage, ErrorType.Validation);
    //}
    public static Error Validation(string code, ValidationResult validationResult)
    {
        var message = string.Join(
            Environment.NewLine,
            validationResult.Errors.Select(e => e.ErrorMessage)
        );

        return new Error(code, message, ErrorType.Validation);
    }
    public static Error NotFound(string code, string message)
        => new(code, message, ErrorType.NotFound);
    public static Error NotFound(string name, object id)
    => new($"{name}.NotFound",$"{name} ({id}) was not found", ErrorType.NotFound);

    public static Error Conflict(string code, string message)
        => new(code, message, ErrorType.Conflict);
    public static Error Forbidden(string code, string message)
        => new(code, message, ErrorType.Forbidden);
    public static Error Cancel(string code, string message)
           => new(code, message, ErrorType.Cancelled);
    public static Error Unexpected(string code, string message)
              => new(code, message, ErrorType.Unexpected);
}

