using Core.Application.DTOs.Identity.User;
namespace Core.Application.Features.Identity.Users.Commands.UpdateUser;

public class UpdateUserCommand : IRequest<Result<UserDTO>>
{
    public UpdateUserDTO UpdateUserDTO { get; set; } = null!;
}