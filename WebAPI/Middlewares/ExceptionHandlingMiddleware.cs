using Core.Application.Exceptions;
using Core.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace WebAPI.Middlewares;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment environment)
{
    private static readonly JsonSerializerOptions JsonOptions =
       new(JsonSerializerDefaults.Web)
       {
           Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
       };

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
        if (context.Response.HasStarted)
        {
            logger.LogWarning(ex, "Response already started; cannot write error response.");
            return;
        }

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
            DbUpdateConcurrencyException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "تعارض هم‌زمانی",
                Detail = "این رکورد توسط کاربر دیگری تغییر کرده است. صفحه را بازخوانی کنید."
            },
            DbUpdateException => new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "تعارض داده",
                Detail = "ذخیره‌ی اطلاعات به‌دلیل تکراری بودن یا وابستگی رکورد ممکن نشد."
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

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(problem, problem.GetType(), JsonOptions));
    }
}