using Core.Application.IServices.SecurityManager;
namespace Core.Application.Features.Identity.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler(IUserService userService)
    : IRequestHandler<DeleteUserCommand, Result>
{
    public Task<Result> Handle(DeleteUserCommand request, CancellationToken ct)
        => userService.SoftDeleteUser(request.Id, ct);
}