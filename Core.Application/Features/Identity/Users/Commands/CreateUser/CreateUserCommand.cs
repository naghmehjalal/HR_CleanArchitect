using Core.Application.DTOs.Identity.User;

namespace Core.Application.Features.Identity.Users.Commands.CreateUser;

public class CreateUserCommand : IRequest<Result<UserDTO>>
{
    public CreateUserDTO CreateUserDTO { get; set; } = null!;
}