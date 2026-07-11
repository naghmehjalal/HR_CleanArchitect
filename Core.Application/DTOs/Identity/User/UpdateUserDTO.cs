namespace Core.Application.DTOs.Identity.User;

public class UpdateUserDTO :BaseUserDTO
{
    public string UserId { get; init; } = default!;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedById { get; set; }


}
