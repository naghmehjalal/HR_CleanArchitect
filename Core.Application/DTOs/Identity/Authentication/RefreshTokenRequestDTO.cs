namespace Core.Application.DTOs.Identity.Authentication;
public class RefreshTokenRequestDTO
{
    public string RefreshToken { get; init; } = default!;
}