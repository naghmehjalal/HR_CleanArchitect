using Core.Domain.Enums;

namespace Core.Application.DTOs.Identity.User;
public class UserDTO 
{
    public Guid UserId { get; init; }

    public string UserName { get; init; } = default!;
    public string Email { get; init; } = default!;

    public string? FirstName { get; init; }
    public string? LastName { get; init; }

    public Gender Gender { get; init; }

    public bool EmailConfirmed { get; init; }
    public bool IsBlocked { get; init; }
    public bool IsDeleted { get; init; }
}
