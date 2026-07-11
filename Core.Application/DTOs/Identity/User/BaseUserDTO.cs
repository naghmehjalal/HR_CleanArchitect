using Core.Domain.Enums;
namespace Core.Application.DTOs.Identity.User;

public class BaseUserDTO
{
    public string UserName { get; init; } = default!;
    public string Email { get; init; } = default!;
    public string Password { get; init; } = default!;
    public string? ConfirmPassword { get; init; } 
    public string? FirstName { get; init; } = null;
    public string? LastName { get; init; } = null;
    public Gender Gender { get; set; }
    public bool EmailConfirmed { get; init; } = false;
    public bool IsBlocked { get; init; } = false;
    public bool IsDeleted { get; init; } = false;
}
