using Core.Application.DTOs.Identity.Role;

namespace Core.Application.IServices.SecurityManager;
public interface IRoleService
{
    Task<Result<RoleDTO>> CreateRole(CreateRoleDTO role, CancellationToken cancellationToken);
    Task<Result<RoleDTO>> UpdateRole(UpdateRoleDTO role, CancellationToken cancellationToken);
    Task<Result> DeleteRole(Guid roleId, CancellationToken cancellationToken);
    Task<bool> RoleNameExistsAsync(string roleName);
    Task<List<RoleDTO>> GetRoles(CancellationToken cancellationToken = default);
    Task<Result<RoleDTO>> GetRole(Guid id, CancellationToken cancellationToken = default);
}