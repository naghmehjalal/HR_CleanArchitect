namespace HR_BlazorApp.Models.Auth;

public class LoginResponse
{
    public string AccessToken { get; init; } = default!;
    public DateTimeOffset AccessTokenExpiresAtUtc { get; init; }
    public string RefreshToken { get; init; } = default!;
}
