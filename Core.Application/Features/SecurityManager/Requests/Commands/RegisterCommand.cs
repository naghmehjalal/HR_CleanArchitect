using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.User;
using MediatR;

namespace Core.Application.Features.SecurityManager.Requests.Commands;

public record RegisterCommand :IRequest<Result<RegisterDTO>>
{
    public RegisterDTO registerDTO { get; init; } = default!;
}
