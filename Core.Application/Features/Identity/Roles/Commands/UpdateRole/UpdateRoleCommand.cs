using Core.Application.DTOs.Identity.Role;
namespace Core.Application.Features.Identity.Roles.Commands.UpdateRole;

public class UpdateRoleCommand : IRequest<Result<RoleDTO>>
{
    public UpdateRoleDTO UpdateRoleDTO { get; set; } = null!;
}