namespace Core.Application.DTOs.Identity.User;
public class UserDTO : BaseUserDTO
{
    public Guid UserId { get; init; } = default!;
    public Guid? CreatedById { get; init; }

    public UserDTO()
    {
        
    }
}
