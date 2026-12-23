using Core.Application.IServices.SecurityManager;

namespace Core.Application.Features.Identity.Roles.Commands.DeleteRole;

public class DeleteRoleCommandHandler(IRoleService roleService)
    : IRequestHandler<DeleteRoleCommand, Result>
{
    public Task<Result> Handle(DeleteRoleCommand request, CancellationToken ct)
        => roleService.DeleteRole(request.Id, ct);
}