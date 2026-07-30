using Core.Application.DTOs.HR.Organization.Department;
namespace Core.Application.Features.HRManager.Organization.Department.Queries.GetDepartmentList;

public class GetDepartmentListQueryHandler: IRequestHandler<GetDepartmentListQuery, IReadOnlyList<DepartmentListDTO>>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;
    public GetDepartmentListQueryHandler(IDepartmentRepository repository
        , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<IReadOnlyList<DepartmentListDTO>> Handle(GetDepartmentListQuery request, CancellationToken cancellationToken)
    {
        var departmentList = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<DepartmentListDTO>>(departmentList);
    }
}
