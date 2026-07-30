namespace Core.Application.DTOs.Identity.User;

public class CreateUserDTO : BaseUserDTO
{
    public Guid? CreatedBy { get; init; }
    public DateTime? CreatedAt { get; set; }
}
