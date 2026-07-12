using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Role;
using Core.Application.DTOs.Identity.User;

namespace Core.Application.IServices.SecurityManager;
public interface ISecurityService
{
    public Task<Result<bool>> SoftDeleteUser(string userId, CancellationToken cancellationToken);
    public Task<Result<UserDTO>> CreateUser(CreateUserDTO createUser, CancellationToken cancellationToken);
    public Task<Result<UserDTO>> UpdateUser(UpdateUserDTO updateUser, CancellationToken cancellationToken);
    public Task<Result<UserDTO>> RegisterAsync(RegisterDTO register, CancellationToken cancellationToken);
    //public Task<IdentityResult> SoftDeleteUser(string userId);
    //public Task<IdentityResult> CreateUser(CreateUserDTO createUser);
    //public Task<IdentityResult> UpdateUser(UpdateUserDTO updateUser);

    public Task<List<UserDTO>> GetExistUsers();
    public Task<List<UserDTO>> GetAllUsers();
    public Task<bool> IsEmailExisting(string email);
    public Task<bool> IsUserNameExisting(string userName);

    public Task<List<UserDTO>> GetUsersOfRole(string roleName);

    #region Role

    //Task<List<IdentityRole>> GetRoles();
    //Task<IdentityRole> GetRole(string id);
    //Task<IdentityResult> CreateRole(CreateRoleDTO role);
    //Task<IdentityResult> UpdateRole(UpdateRoleDTO role);
    //Task<IdentityResult> DeleteRole(string id);

    //Task<List<RoleSelectionDTO>> GetRolesWithSelectionForUserAsync(string userId);
    // List<RoleSelectionDTO> GetRolesWithSelectionForUser(string userId);
    Task<RoleSelectionOfUserDTO> GetRolesWithSelectionForUserAsync(string userId);

    Task<bool> IsRoleNameExisting(string roleName);

    #endregion
}
