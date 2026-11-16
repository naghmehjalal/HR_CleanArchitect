using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails;

public class GetDegreeByIdQueryHandler(
    IDegreeRepository repository,
    IMapper mapper)
    : IRequestHandler<GetDegreeByIdQuery, Result<DegreeDetailsDTO>>
{
    public async Task<Result<DegreeDetailsDTO>> Handle(
        GetDegreeByIdQuery request, CancellationToken cancellationToken)
    {
        var degree = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (degree is null)
            return Result<DegreeDetailsDTO>.Failure(
                Error.NotFoundById("Degree", request.Id));

        return Result<DegreeDetailsDTO>.Success(
            mapper.Map<DegreeDetailsDTO>(degree));
    }
}