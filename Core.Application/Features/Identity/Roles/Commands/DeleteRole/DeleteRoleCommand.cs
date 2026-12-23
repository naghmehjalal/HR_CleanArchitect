namespace Core.Application.Features.Identity.Roles.Commands.DeleteRole;
public class DeleteRoleCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}
