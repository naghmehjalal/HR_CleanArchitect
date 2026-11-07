using Core.Application.Common.Enums;
using Core.Application.Common.Results;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Extensions;

public static class ResultExtensions
{
    public static IActionResult ToProblem(this Result result)
    {
        if (result.IsSuccess)
            throw new InvalidOperationException("نتیجه‌ی موفق نمی‌تواند به ProblemDetails تبدیل شود.");

        var error = result.Error;
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            ErrorType.Cancelled => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        if (error.Type == ErrorType.Validation && error.ValidationErrors is not null)
        {
            var validation = new ValidationProblemDetails(
                error.ValidationErrors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = status,
                Title = error.Message,
                Type = error.Code
            };
            return new ObjectResult(validation) { StatusCode = status };
        }

        var problem = new ProblemDetails
        {
            Status = status,
            Title = error.Message,
            Type = error.Code
        };
        return new ObjectResult(problem) { StatusCode = status };
    }
}