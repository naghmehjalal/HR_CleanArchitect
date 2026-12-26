using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;

namespace HR_BlazorApp.Services.Common.Http;

public abstract class AuthorizedApiClientBase(HttpClient http, AuthenticationStateProvider auth)
    : ApiClientBase(http)
{
    protected async Task AuthorizeAsync()
    {
        var state = await auth.GetAuthenticationStateAsync();
        var token = state.User.FindFirst("access_token")?.Value;

        Http.DefaultRequestHeaders.Authorization =
            token is null ? null : new AuthenticationHeaderValue("Bearer", token);
    }

    protected async Task<ApiResult<T>> SendAuthorizedAsync<T>(
    Func<Task<HttpResponseMessage>> send, CancellationToken ct = default)
    {
        await AuthorizeAsync();
        return await SendAsync<T>(send, ct);
    }

    protected async Task<ApiResult> SendAuthorizedAsync(
    Func<Task<HttpResponseMessage>> send, CancellationToken ct = default)
    {
        await AuthorizeAsync();
        return await SendAsync(send, ct);
    }
}