using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationsByEmployeeId;

public class GetEducationsByEmployeeIdQuery : IRequest<Result<IReadOnlyList<EducationListDTO>>>
{
    public Guid EmployeeId { get; set; }
}