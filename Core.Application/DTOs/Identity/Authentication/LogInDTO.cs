namespace Core.Application.DTOs.Identity.Authentication;

public class LoginDTO
{
    // نام کاربری یا ایمیل
    public string Identifier { get; init; } = default!;
    public string Password { get; init; } = default!;
}
