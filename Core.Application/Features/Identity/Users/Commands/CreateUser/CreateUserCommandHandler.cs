using Core.Application.DTOs.Identity.User;
using Core.Application.IServices.SecurityManager;
namespace Core.Application.Features.Identity.Users.Commands.CreateUser;

public class CreateUserCommandHandler(IUserService userService)
    : IRequestHandler<CreateUserCommand, Result<UserDTO>>
{
    public Task<Result<UserDTO>> Handle(CreateUserCommand request, CancellationToken ct)
        => userService.CreateUser(request.CreateUserDTO, ct);
}