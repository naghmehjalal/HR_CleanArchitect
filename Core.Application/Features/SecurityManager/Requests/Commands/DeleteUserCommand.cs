using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.User;
using MediatR;

namespace Core.Application.Features.SecurityManager.Requests.Commands;

public record DeleteUserCommand :IRequest<Result<UserDTO>>
{
    public required string UserId { get; init; }
}
