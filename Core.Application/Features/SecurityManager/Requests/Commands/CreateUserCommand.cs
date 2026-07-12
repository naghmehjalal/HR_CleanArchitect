using Core.Application.DTOs.Identity.User;
using MediatR;
using Core.Application.Common.Results;

namespace Core.Application.Features.SecurityManager.Requests.Commands;
public record CreateUserCommand : IRequest<Result<UserDTO>>
{
    public CreateUserDTO createUserDTO{ get; init; } = default!;
}
