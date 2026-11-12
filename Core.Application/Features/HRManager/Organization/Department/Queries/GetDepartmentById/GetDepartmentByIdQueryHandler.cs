using Core.Application.DTOs.HR.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentById;

public class GetDepartmentByIdQueryHandler(IDepartmentRepository repository, IMapper mapper)
    : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDetailsDTO>>
{
    public async Task<Result<DepartmentDetailsDTO>> Handle(
        GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
            return Error.NotFoundById("Department", request.Id);

        return mapper.Map<DepartmentDetailsDTO>(department);
    }
}