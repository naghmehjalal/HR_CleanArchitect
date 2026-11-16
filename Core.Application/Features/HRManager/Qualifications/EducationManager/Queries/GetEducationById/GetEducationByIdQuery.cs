using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById;

public class GetEducationByIdQuery : IRequest<Result<EducationDetailsDTO>>
{
    public Guid Id { get; set; }
}