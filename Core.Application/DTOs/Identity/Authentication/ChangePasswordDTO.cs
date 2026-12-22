namespace Core.Application.DTOs.Identity.Authentication;
public class ChangePasswordDTO
{
    public string CurrentPassword { get; init; } = default!;
    public string NewPassword { get; init; } = default!;
    public string ConfirmPassword { get; init; } = default!;
}
