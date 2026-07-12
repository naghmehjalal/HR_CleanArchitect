using Core.Application.DTOs.HR.Qualifications.Degree;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Queries.GetDegreeList;

public class GetDegreeListQuery :IRequest<IReadOnlyList<DegreeListDTO>>
{
}
