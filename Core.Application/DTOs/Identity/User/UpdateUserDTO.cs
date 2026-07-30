namespace Core.Application.DTOs.Identity.User;

public class UpdateUserDTO :BaseUserDTO
{
    public Guid UserId { get; init; } = default!;
    public Guid? ModifiedBy { get; set; }
    public DateTimeOffset? ModifiedAtUtc { get; set; }
    //public DateTime? UpdatedAt { get; set; }
    //public string? UpdatedById { get; set; }


}
