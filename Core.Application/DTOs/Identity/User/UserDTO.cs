namespace Core.Application.DTOs.Identity.User;
public class UserDTO : BaseUserDTO
{
    public string UserId { get; init; } = default!;
    public string? CreatedById { get; init; }

    public UserDTO()
    {
        
    }
}
