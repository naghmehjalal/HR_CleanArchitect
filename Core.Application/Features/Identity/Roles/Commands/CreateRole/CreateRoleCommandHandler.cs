using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Roles.Commands.CreateRole;

public class CreateRoleCommandHandler(IRoleService roleService)
    : IRequestHandler<CreateRoleCommand, Result<RoleDTO>>
{
    public Task<Result<RoleDTO>> Handle(CreateRoleCommand request, CancellationToken ct)
        => roleService.CreateRole(request.CreateRoleDTO, ct);
}
