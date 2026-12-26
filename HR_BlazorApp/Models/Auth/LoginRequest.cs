namespace HR_BlazorApp.Models.Auth;
public class LoginRequest
{
    // نام کاربری یا ایمیل
    public string Identifier { get; set; } = default!;
    public string Password { get; set; } = default!;
}
