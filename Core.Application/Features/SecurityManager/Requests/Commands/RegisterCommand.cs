using Core.Application.Common.Results;
using Core.Application.DTOs.Identity.Authentication;
using MediatR;

namespace Core.Application.Features.SecurityManager.Requests.Commands;

public record RegisterCommand :IRequest<Result<RegisterDTO>>
{
    public RegisterDTO registerDTO { get; init; } = default!;
}
