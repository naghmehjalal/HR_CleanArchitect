using Core.Application.DTOs.HR.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentList;

public class GetDepartmentListQueryHandler(IDepartmentRepository repository, IMapper mapper)
    : IRequestHandler<GetDepartmentListQuery, IReadOnlyList<DepartmentListDTO>>
{
    public async Task<IReadOnlyList<DepartmentListDTO>> Handle(
        GetDepartmentListQuery request, CancellationToken cancellationToken)
    {
        var departments = await repository.GetAllAsync(cancellationToken);
        return mapper.Map<IReadOnlyList<DepartmentListDTO>>(departments);
    }
}