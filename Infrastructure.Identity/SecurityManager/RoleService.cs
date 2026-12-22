using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Identity.SecurityManager;

public class RoleService(RoleManager<ApplicationRole> roleManager,
                         UserManager<ApplicationUser> userManager,
                         ILogger<RoleService> logger) : IRoleService
{
    private Task<ApplicationRole?> FindActiveAsync(Guid id, CancellationToken ct)
        => roleManager.Roles.FirstOrDefaultAsync(r => r.Id == id, ct);

    private static RoleDTO ToDto(ApplicationRole r)
        => new() { Id = r.Id, Name = r.Name! };

    private static bool IsProtected(string? name)
        => RoleNames.Protected.Contains(name, StringComparer.OrdinalIgnoreCase);

    // Duplicate/invalid name -> Validation, anything else -> Unexpected.
    // Descriptions come from PersianIdentityErrorDescriber.
    private static Result<T> Fail<T>(string code, IdentityResult result)
    {
        var message = string.Join("، ", result.Errors.Select(e => e.Description));
        var isValidation = result.Errors.Any(e =>
            e.Code is nameof(IdentityErrorDescriber.DuplicateRoleName)
                   or nameof(IdentityErrorDescriber.InvalidRoleName));

        return Result<T>.Failure(isValidation
            ? Error.Validation(code, message)
            : Error.Unexpected(code, message));
    }

    public async Task<Result<RoleDTO>> CreateRole(CreateRoleDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role = new ApplicationRole(dto.Name);
            var result = await roleManager.CreateAsync(role);

            return result.Succeeded
                ? Result<RoleDTO>.Success(ToDto(role))
                : Fail<RoleDTO>("Role.CreateRole", result);
        }
        catch (OperationCanceledException)
        {
            return Result<RoleDTO>.Failure(Error.Cancelled("Role.CreateRole", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while creating role {RoleName}", dto.Name);
            return Result<RoleDTO>.Failure(Error.Unexpected("Role.CreateRole", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result<RoleDTO>> UpdateRole(UpdateRoleDTO dto, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role = await FindActiveAsync(dto.RoleId, cancellationToken);
            if (role is null)
                return Result<RoleDTO>.Failure(Error.NotFound("Role.UpdateRole", IdentityMessages.Role.NotFound));

            if (IsProtected(role.Name))
                return Result<RoleDTO>.Failure(Error.Validation("Role.UpdateRole", IdentityMessages.Role.CannotRename));

            role.Name = dto.Name;
            var result = await roleManager.UpdateAsync(role);

            return result.Succeeded
                ? Result<RoleDTO>.Success(ToDto(role))
                : Fail<RoleDTO>("Role.UpdateRole", result);
        }
        catch (OperationCanceledException)
        {
            return Result<RoleDTO>.Failure(Error.Cancelled("Role.UpdateRole", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while updating role {RoleId}", dto.RoleId);
            return Result<RoleDTO>.Failure(Error.Unexpected("Role.UpdateRole", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result> DeleteRole(Guid roleId, CancellationToken cancellationToken)
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role = await FindActiveAsync(roleId, cancellationToken);
            if (role is null)
                return Result.Failure(Error.NotFound("Role.DeleteRole", IdentityMessages.Role.NotFound));

            if (IsProtected(role.Name))
                return Result.Failure(Error.Validation("Role.DeleteRole", IdentityMessages.Role.CannotDelete));

            var usersInRole = await userManager.GetUsersInRoleAsync(role.Name!);
            if (usersInRole.Count > 0)
                return Result.Failure(Error.Validation("Role.DeleteRole", IdentityMessages.Role.InUse));

            var result = await roleManager.DeleteAsync(role);
            return result.Succeeded
                ? Result.Success()
                : result.ToFailure("Role.DeleteRole");
        }
        catch (OperationCanceledException)
        {
            return Result.Failure(Error.Cancelled("Role.DeleteRole", IdentityMessages.Common.Canceled));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error while deleting role {RoleId}", roleId);
            return Result.Failure(Error.Unexpected("Role.DeleteRole", IdentityMessages.Common.Unexpected));
        }
    }

    public async Task<Result<RoleDTO>> GetRole(Guid id, CancellationToken cancellationToken = default)
    {
        var role = await FindActiveAsync(id, cancellationToken);
        return role is null
            ? Result<RoleDTO>.Failure(Error.NotFound("Role.GetRole", IdentityMessages.Role.NotFound))
            : Result<RoleDTO>.Success(ToDto(role));
    }

    public Task<List<RoleDTO>> GetRoles(CancellationToken cancellationToken = default)
        => roleManager.Roles
            .AsNoTracking()
            .Select(r => new RoleDTO { Id = r.Id, Name = r.Name! })
            .ToListAsync(cancellationToken);

    public Task<bool> RoleNameExistsAsync(string roleName)
        => roleManager.RoleExistsAsync(roleName);


}