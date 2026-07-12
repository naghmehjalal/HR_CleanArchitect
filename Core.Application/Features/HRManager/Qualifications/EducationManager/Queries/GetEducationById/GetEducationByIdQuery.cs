using Core.Application.DTOs.HR.Qualifications.Education;
using MediatR;
namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationById;
public class GetEducationByIdQuery : IRequest<EducationDetailsDTO>
{
    public Guid Id { get; set; }
}
