using Core.Application.DTOs.HR.Organization.Position;

namespace Core.Application.Features.HRManager.Organization.Position.Queries.GetPositionList;

public class GetPositionListQueryHandler(
    IPositionRepository positionRepository,
    IMapper mapper) : IRequestHandler<GetPositionListQuery, IReadOnlyList<PositionListDTO>>
{
    public async Task<IReadOnlyList<PositionListDTO>> Handle(
        GetPositionListQuery request, CancellationToken cancellationToken)
    {
        var positions = await positionRepository.GetAllWithDepartmentAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<PositionListDTO>>(positions);
    }
}