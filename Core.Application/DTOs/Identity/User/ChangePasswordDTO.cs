namespace Core.Application.DTOs.Identity.User
{
    public class ChangePasswordDTO
    {
        public Guid UserId { get; init; }
        public string CurrentPassword { get; init; } = default!;
        public string NewPassword { get; init; } = default!;
        public string ConfirmPassword { get; init; } = default!;
    }
}
