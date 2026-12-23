using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Roles.Queries.GetRoleById;

public class GetRoleByIdQueryHandler(IRoleService roleService)
    : IRequestHandler<GetRoleByIdQuery, Result<RoleDTO>>
{
    public Task<Result<RoleDTO>> Handle(GetRoleByIdQuery request, CancellationToken ct)
        => roleService.GetRole(request.Id, ct);
}