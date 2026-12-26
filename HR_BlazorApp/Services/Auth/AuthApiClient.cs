using HR_BlazorApp.Models.Auth;
using HR_BlazorApp.Services.Common;

namespace HR_BlazorApp.Services.Auth;

public class AuthApiClient(HttpClient http) : ApiClientBase(http)
{
    private const string Endpoint = "api/auth/";

    public Task<ApiResult<LoginResponse>> LoginAsync(LoginRequest request, CancellationToken ct = default)
        => SendAsync<LoginResponse>(
            () => Http.PostAsJsonAsync(Endpoint + "login", request, ct), ct);

    public Task<HttpResponseMessage> LogoutAsync(string refreshToken, CancellationToken ct = default)
    => Http.PostAsJsonAsync(Endpoint + "logout", new { refreshToken }, ct);
}