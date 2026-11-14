using Core.Application.Contracts;
using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionById;

public class GetPositionByIdQueryHandler(
    IPositionRepository positionRepository,
    IMapper mapper) : IRequestHandler<GetPositionByIdQuery, Result<PositionDetailsDTO>>
{
    public async Task<Result<PositionDetailsDTO>> Handle(
        GetPositionByIdQuery request, CancellationToken cancellationToken)
    {
        var position = await positionRepository.GetByIdWithDepartmentAsync(
            request.Id, cancellationToken);

        if (position is null)
            return Error.NotFoundById("Position", request.Id);

        return mapper.Map<PositionDetailsDTO>(position);
    }
}