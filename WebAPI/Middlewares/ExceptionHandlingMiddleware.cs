using System.Text.Json;
using Core.Application.Exceptions;
using Core.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Middlewares;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // کلاینت درخواست را لغو کرده؛ خطا نیست
            logger.LogInformation("Request cancelled by client: {Path}", context.Request.Path);

            // کد غیررسمی nginx برای «کلاینت اتصال را بست»
            if (!context.Response.HasStarted)
                context.Response.StatusCode = 499;
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }
    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var problem = ex switch
        {
            ValidationException ve => new ValidationProblemDetails(
                ve.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "خطای اعتبارسنجی"
            },
            NotFoundException => new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "یافت نشد",
                Detail = ex.Message
            },
            BadRequestException or DomainException => new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "درخواست نامعتبر",
                Detail = ex.Message
            },
            UnauthorizedAccessException => new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "دسترسی غیرمجاز"
            },
            _ => new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "خطای داخلی سرور",
                // جزئیات خطا فقط در محیط توسعه نمایش داده می‌شود
                Detail = environment.IsDevelopment() ? ex.ToString() : null
            }
        };

        if (problem.Status >= 500)
            logger.LogError(ex, "Unhandled exception");
        else
            logger.LogWarning("{Type}: {Message}", ex.GetType().Name, ex.Message);

        problem.Instance = context.Request.Path;
        problem.Extensions["traceId"] = context.TraceIdentifier;
        context.Response.StatusCode = problem.Status!.Value;
        context.Response.ContentType = "application/problem+json";

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem, problem.GetType(),
            new JsonSerializerOptions(JsonSerializerDefaults.Web)));
    }
}