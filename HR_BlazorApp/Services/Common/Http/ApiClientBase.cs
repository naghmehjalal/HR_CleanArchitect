using System.Net.Http.Json;

namespace HR_BlazorApp.Services.Common;

public abstract class ApiClientBase(HttpClient http)
{
    protected HttpClient Http => http;

    private sealed class ProblemDto
    {
        public string? Title { get; set; }
        public string? Detail { get; set; }
        public string? TraceId { get; set; }
        public Dictionary<string, string[]>? Errors { get; set; }
    }

    // درخواست بدون مقدار برگشتی (Update / Delete)
    protected async Task<ApiResult> SendAsync(
        Func<Task<HttpResponseMessage>> call, CancellationToken ct)
    {
        try
        {
            using var response = await call();
            return response.IsSuccessStatusCode
                ? ApiResult.Ok()
                : ApiResult.Fail(await ReadErrorAsync(response, ct));
        }
        catch (HttpRequestException)
        {
            return ApiResult.Fail(ConnectionError());
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult.Fail(new ApiError(0, "زمان پاسخ‌گویی سرور به پایان رسید", null, null, null));
        }
    }

    // درخواست با مقدار برگشتی (Get / Create)
    protected async Task<ApiResult<T>> SendAsync<T>(
        Func<Task<HttpResponseMessage>> call, CancellationToken ct)
    {
        try
        {
            using var response = await call();
            if (!response.IsSuccessStatusCode)
                return ApiResult<T>.Fail(await ReadErrorAsync(response, ct));

            var value = await response.Content.ReadFromJsonAsync<T>(ct);
            return ApiResult<T>.Ok(value!);
        }
        catch (HttpRequestException)
        {
            return ApiResult<T>.Fail(ConnectionError());
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            return ApiResult<T>.Fail(new ApiError(0, "زمان پاسخ‌گویی سرور به پایان رسید", null, null, null));
        }
    }

    private static ApiError ConnectionError()
        => new(0, "ارتباط با سرور برقرار نشد", null, null, null);

    private static async Task<ApiError> ReadErrorAsync(HttpResponseMessage r, CancellationToken ct)
    {
        var status = (int)r.StatusCode;

        if (r.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            var p = await r.Content.ReadFromJsonAsync<ProblemDto>(ct);
            if (p is not null)
                return new ApiError(status, p.Title ?? "خطا", p.Detail, p.Errors, p.TraceId);
        }

        // بدنه‌ی خالی یا فرمت ناشناخته
        var title = status switch
        {
            401 => "نیاز به ورود دارید",
            403 => "اجازه‌ی دسترسی ندارید",
            404 => "یافت نشد",
            _ => "خطای نامشخص"
        };
        return new ApiError(status, title, null, null, null);
    }
}