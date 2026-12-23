using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;
using Infrastructure.Identity.AspNetIdentity;
using Infrastructure.Identity.Constant;
using Infrastructure.Identity.SecurityManager;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

public class UserRoleService(UserManager<ApplicationUser> userManager,
                             RoleManager<ApplicationRole> roleManager,
                             ITokenService tokenService) : IUserRoleService
{
    public async Task<Result<List<RoleDTO>>> GetUserRoles(Guid userId, CancellationToken ct)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == userId, ct);
        if (user is null)
            return Result<List<RoleDTO>>.Failure(
                Error.NotFound("UserRole.Get", IdentityMessages.User.NotFound));

        var names = await userManager.GetRolesAsync(user);
        var roles = await roleManager.Roles
            .Where(r => names.Contains(r.Name!))
            .Select(r => new RoleDTO { Id = r.Id, Name = r.Name! })
            .ToListAsync(ct);

        return Result<List<RoleDTO>>.Success(roles);
    }

    public async Task<Result> AssignRoles(AssignRolesDTO dto, CancellationToken ct)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.Id == dto.UserId, ct);
        if (user is null)
            return Result.Failure(Error.NotFound("UserRole.Assign", IdentityMessages.User.NotFound));

        var ids = dto.RoleIds.Distinct().ToList();
        var requested = await roleManager.Roles
            .Where(r => ids.Contains(r.Id))
            .Select(r => r.Name!)
            .ToListAsync(ct);

        if (requested.Count != ids.Count)
            return Result.Failure(Error.NotFound("UserRole.Assign", IdentityMessages.Role.NotFound));

        var current = await userManager.GetRolesAsync(user);
        var toAdd = requested.Except(current).ToList();
        var toRemove = current.Except(requested).ToList();

        if (toAdd.Count == 0 && toRemove.Count == 0)
            return Result.Success();

        // The last admin must keep the Admin role
        if (toRemove.Contains(RoleNames.Admin) &&
            (await userManager.GetUsersInRoleAsync(RoleNames.Admin)).Count <= 1)
            return Result.Failure(Error.Conflict(
                "UserRole.Assign", IdentityMessages.User.CannotRemoveLastAdmin));

        var add = await userManager.AddToRolesAsync(user, toAdd);
        if (!add.Succeeded)
            return add.ToFailure("UserRole.Assign");

        var remove = await userManager.RemoveFromRolesAsync(user, toRemove);
        if (!remove.Succeeded)
            return remove.ToFailure("UserRole.Assign");

        // New roles take effect at the next login
        await tokenService.RevokeAllForUserAsync(user.Id, ct);
        return Result.Success();
    }
}