using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;

public class GetPositionByIdQuery : IRequest<Result<PositionDetailsDTO>>
{
    public Guid Id { get; set; }
}