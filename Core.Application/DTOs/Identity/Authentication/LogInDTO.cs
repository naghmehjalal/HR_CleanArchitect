namespace Core.Application.DTOs.Identity.Authentication
{
    public class LogInDTO
    {
        public string UserName { get; init; } = default!;
        public string Password { get; init; } = default!;
    }
}
