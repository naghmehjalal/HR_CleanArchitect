using Core.Application.DTOs.Identity.Role;
namespace Core.Application.IServices.SecurityManager
{
    public interface IRoleService
    {
        public  Task<Result<RoleDTO>> CreateRole(CreateRoleDTO role, CancellationToken cancellationToken);
        public Task<Result<RoleDTO>> UpdateRole(UpdateRoleDTO role, CancellationToken cancellationToken);
        public Task<Result<bool>> DeleteRole(Guid roleId, CancellationToken cancellationToken);
        public Task<bool> RoleNameExistsAsync(string roleName);
        public Task<List<RoleDTO>> GetRoles();
        public Task<RoleDTO> GetRole(Guid id);
    }
}
