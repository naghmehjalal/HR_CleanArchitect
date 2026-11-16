using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails;

public class GetDegreeByIdQuery : IRequest<Result<DegreeDetailsDTO>>
{
    public Guid Id { get; set; }
}