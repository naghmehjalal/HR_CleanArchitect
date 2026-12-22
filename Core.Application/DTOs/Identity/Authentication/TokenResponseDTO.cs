namespace Core.Application.DTOs.Identity.Authentication;
public class TokenResponseDTO
{
    public string AccessToken { get; init; } = default!;
    public DateTimeOffset AccessTokenExpiresAtUtc { get; init; }
    public string RefreshToken { get; init; } = default!;
}