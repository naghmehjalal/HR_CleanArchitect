using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.SecurityManager;
namespace Core.Application.Features.Identity.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(IUserService userService)
    : IRequestHandler<UpdateUserCommand, Result<UserDTO>>
{
    public Task<Result<UserDTO>> Handle(UpdateUserCommand request, CancellationToken ct)
        => userService.UpdateUser(request.UpdateUserDTO, ct);
}