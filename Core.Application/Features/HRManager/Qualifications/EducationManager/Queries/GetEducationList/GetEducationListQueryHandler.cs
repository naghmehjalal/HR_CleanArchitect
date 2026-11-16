using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationList;

public class GetEducationListQueryHandler(
    IEducationRepository repository,
    IMapper mapper)
    : IRequestHandler<GetEducationListQuery, IReadOnlyList<EducationListDTO>>
{
    public async Task<IReadOnlyList<EducationListDTO>> Handle(
        GetEducationListQuery request, CancellationToken cancellationToken)
    {
        var educations = await repository.GetAllWithDetailsAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<EducationListDTO>>(educations);
    }
}