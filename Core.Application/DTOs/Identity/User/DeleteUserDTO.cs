namespace Core.Application.DTOs.Identity.User;

public class DeleteUserDTO: BaseUserDTO
{
    public string UserId { get; set; } = default!;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedById { get; set; }

}
