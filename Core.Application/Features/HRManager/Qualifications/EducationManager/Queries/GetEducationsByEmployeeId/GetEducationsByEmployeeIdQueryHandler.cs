using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationsByEmployeeId;

public class GetEducationsByEmployeeIdQueryHandler(
    IEducationRepository repository,
    IEmployeeRepository employeeRepository,
    IMapper mapper)
    : IRequestHandler<GetEducationsByEmployeeIdQuery, Result<IReadOnlyList<EducationListDTO>>>
{
    public async Task<Result<IReadOnlyList<EducationListDTO>>> Handle(
        GetEducationsByEmployeeIdQuery request, CancellationToken cancellationToken)
    {
        if (await employeeRepository.GetByIdAsync(request.EmployeeId, cancellationToken) is null)
            return Result.Failure<IReadOnlyList<EducationListDTO>>(
                Error.NotFoundById("Employee", request.EmployeeId));

        var educations = await repository.GetByEmployeeIdWithDetailsAsync(
            request.EmployeeId, cancellationToken);

        return Result.Success(
            mapper.Map<IReadOnlyList<EducationListDTO>>(educations));
    }
}