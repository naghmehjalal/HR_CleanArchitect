namespace Core.Application.DTOs.Identity.User;

public class CreateUserDTO : BaseUserDTO
{
    public string? CreatedById { get; init; }
    public DateTime? CreatedAt { get; set; }
}
