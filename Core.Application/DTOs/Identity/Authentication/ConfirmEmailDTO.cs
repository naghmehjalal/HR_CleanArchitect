namespace Core.Application.DTOs.Identity.Authentication;

public class ConfirmEmailDTO
{
    public Guid UserId { get; init; }
    public string Token { get; init; } = default!;
}
