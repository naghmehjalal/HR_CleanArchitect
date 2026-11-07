//using Core.Application.Common.Results;
//using Core.Application.DTOs.Identity.Role;
//using Core.Application.DTOs.Identity.User;
//using Core.Application.IServices.SecurityManager;
//using Infrastructure.Identity.AspNetIdentity;
//using Microsoft.AspNetCore.Identity;

//namespace Infrastructure.Identity.SecurityManager
//{
//    public class RoleService(RoleManager<ApplicationRole> roleManager) : IRoleService
//    {
//        private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
//        public async Task<Result<RoleDTO>> CreateRole(CreateRoleDTO createRoleDTO, CancellationToken cancellationToken)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();
//                var newRole = new ApplicationRole(createRoleDTO.Name);
//                var result = await _roleManager.CreateAsync(newRole);
//                if (!result.Succeeded)
//                {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<RoleDTO>.Failure(Error.Unexpected("Role.CreateRole", message));
//                }

//                var roleDto = new RoleDTO
//                {
//                    Name = createRoleDTO.Name
//                };
//                return Result<RoleDTO>.Success(roleDto);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<RoleDTO>.Failure(Error.Cancel("Role.CreateRole", message));
//            }
//            catch (Exception)
//            {
//                return Result<RoleDTO>.Failure(Error.Unexpected("Role.CreateRole", "An unexpected error occurred."));
//            }
//        }

//        public async Task<Result<RoleDTO>> UpdateRole(UpdateRoleDTO updateRoleDTO, CancellationToken cancellationToken)
//        {
//            try
//            {
//                cancellationToken.ThrowIfCancellationRequested();
//                var role = await _roleManager.FindByIdAsync(updateRoleDTO.RoleId.ToString());

//                if (role is null)
//                    return Result<RoleDTO>.Failure(Error.NotFound("Role.UpdateRole", $"Role with id '{updateRoleDTO.RoleId}' was not found."));

//                role.Name = updateRoleDTO.Name;
//                var result = await _roleManager.UpdateAsync(role);

//                if (!result.Succeeded)
//                {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<RoleDTO>.Failure(Error.Unexpected("Role.UpdateRole", message));
//                }

//                var roleDto = new RoleDTO { Name = updateRoleDTO.Name };

//                return Result<RoleDTO>.Success(roleDto);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<RoleDTO>.Failure(Error.Cancel("Role.UpdateRole", message));
//            }
//            catch (Exception)
//            {
//                return Result<RoleDTO>.Failure(Error.Unexpected("Role.UpdateRole", "Unexpected error"));
//            }
//        }

//        public async Task<Result<bool>> DeleteRole(Guid roleId, CancellationToken cancellationToken)
//        {
//            try
//            {
//                var role = await _roleManager.FindByIdAsync(roleId.ToString());
//                if (role is null)
//                    return Result<bool>.Failure(Error.NotFound("Role.DeleteRole", $"Role with id '{roleId}' was not found."));

//                var result = await _roleManager.DeleteAsync(role);
//                if (!result.Succeeded) {
//                    var message = string.Join(", ", result.Errors.Select(e => e.Description));
//                    return Result<bool>.Failure(Error.Unexpected("Role.DeleteRole", message));
//                }
//                return Result<bool>.Success(true);
//            }
//            catch (OperationCanceledException)
//            {
//                var message = "Operation was canceled.";
//                return Result<bool>.Failure(Error.Cancel("Role.DeleteRole", message));
//            }
//            catch (Exception)
//            {
//                return Result<bool>.Failure(Error.Unexpected("Role.DeleteRole", "Unexpected error"));
//            }
//        }

//        public Task<RoleDTO> GetRole(Guid id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<List<RoleDTO>> GetRoles()
//        {
//            throw new NotImplementedException();
//        }

//        public Task<bool> RoleNameExistsAsync(string roleName)
//        {
//            throw new NotImplementedException();
//        }


//    }
//}
