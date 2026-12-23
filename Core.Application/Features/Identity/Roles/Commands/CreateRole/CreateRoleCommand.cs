using Core.Application.DTOs.Identity.Role;

namespace Core.Application.Features.Identity.Roles.Commands.CreateRole;

public class CreateRoleCommand : IRequest<Result<RoleDTO>>
{
    public CreateRoleDTO CreateRoleDTO { get; set; } = null!;
}
