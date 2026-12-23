using Core.Application.DTOs.Identity.Role;
namespace Core.Application.IServices.SecurityManager;
public interface IUserRoleService
{
    Task<Result<List<RoleDTO>>> GetUserRoles(Guid userId, CancellationToken ct);
    Task<Result> AssignRoles(AssignRolesDTO dto, CancellationToken ct);
}