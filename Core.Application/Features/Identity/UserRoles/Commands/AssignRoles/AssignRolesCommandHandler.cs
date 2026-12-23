using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.UserRoles.Commands.AssignRoles;

public class AssignRolesCommandHandler(IUserRoleService service)
    : IRequestHandler<AssignRolesCommand, Result>
{
    public Task<Result> Handle(AssignRolesCommand request, CancellationToken ct)
        => service.AssignRoles(request.AssignRolesDTO, ct);
}