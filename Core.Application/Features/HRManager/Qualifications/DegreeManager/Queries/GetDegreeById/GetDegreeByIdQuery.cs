using Core.Application.DTOs.HR.Qualifications.Degree;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeDetails;
public class GetDegreeByIdQuery :IRequest<DegreeDetailsDTO>
{
    public Guid Id { get; set; }
}
