namespace Core.Application.DTOs.Identity.Role;
public class UpdateRoleDTO
{
    public Guid RoleId { get; set; }
    public required string Name { get; set; }
}
