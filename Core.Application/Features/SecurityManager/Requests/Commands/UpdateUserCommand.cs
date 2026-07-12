using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.User;
using MediatR;

namespace Core.Application.Features.SecurityManager.Requests.Commands;
public record UpdateUserCommand : IRequest<Result<UserDTO>>
{
    public  UpdateUserDTO updateUserDTO { get; init; } = default!;
}
