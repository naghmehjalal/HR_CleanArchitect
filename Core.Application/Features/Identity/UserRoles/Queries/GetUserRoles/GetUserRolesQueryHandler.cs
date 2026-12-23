using Core.Application.DTOs.Identity.Role;
using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.UserRoles.Queries.GetUserRoles;

public class GetUserRolesQueryHandler(IUserRoleService service)
    : IRequestHandler<GetUserRolesQuery, Result<List<RoleDTO>>>
{
    public Task<Result<List<RoleDTO>>> Handle(GetUserRolesQuery request, CancellationToken ct)
        => service.GetUserRoles(request.UserId, ct);
}