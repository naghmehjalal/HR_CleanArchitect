using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById;

public class GetEducationByIdQueryHandler(
    IEducationRepository repository,
    IMapper mapper)
    : IRequestHandler<GetEducationByIdQuery, Result<EducationDetailsDTO>>
{
    public async Task<Result<EducationDetailsDTO>> Handle(
        GetEducationByIdQuery request, CancellationToken cancellationToken)
    {
        var education = await repository.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (education is null)
            return Result<EducationDetailsDTO>.Failure(
                Error.NotFoundById("Education", request.Id));

        return Result<EducationDetailsDTO>.Success(
            mapper.Map<EducationDetailsDTO>(education));
    }
}