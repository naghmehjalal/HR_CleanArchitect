using Core.Domain.Enums;
namespace Core.Application.DTOs.Identity.User;
public class UpdateUserDTO 
{
    public Guid Id { get; set; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public Gender Gender { get; init; }
}
