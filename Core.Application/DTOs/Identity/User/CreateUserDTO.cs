using Core.Domain.Enums;

namespace Core.Application.DTOs.Identity.User;

public class CreateUserDTO
{
    public string UserName { get; init; } = default!;
    public string Email { get; init; } = default!;

    public string Password { get; init; } = default!;
    public string ConfirmPassword { get; init; } = default!;

    public string? FirstName { get; init; }
    public string? LastName { get; init; }

    public Gender Gender { get; init; }
}