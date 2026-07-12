using Core.Application.DTOs.HR.Qualifications.Education;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Queries.GetEducationList
{
    public class GetEducationListQuery : IRequest<IReadOnlyList<EducationListDTO>>
    {

    }
}
