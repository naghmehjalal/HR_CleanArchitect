using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeList;

public class GetDegreeListQueryHandler(
    IDegreeRepository repository,
    IMapper mapper)
    : IRequestHandler<GetDegreeListQuery, IReadOnlyList<DegreeListDTO>>
{
    public async Task<IReadOnlyList<DegreeListDTO>> Handle(
        GetDegreeListQuery request, CancellationToken cancellationToken)
    {
        var degrees = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<DegreeListDTO>>(degrees);
    }
}