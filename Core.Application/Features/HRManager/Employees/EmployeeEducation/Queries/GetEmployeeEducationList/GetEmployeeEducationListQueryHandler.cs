using Core.Application.DTOs.HR.Employees.EmployeeEducation;
namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationList;

public class GetEmployeeEducationListQueryHandler : IRequestHandler<GetEmployeeEducationListQuery, Result<IReadOnlyList<EmployeeEducationListDTO>>>
{
    private readonly IEmployeeEducationRepository _repository;
    private readonly IMapper _mapper;

    public GetEmployeeEducationListQueryHandler(IEmployeeEducationRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<Result<IReadOnlyList<EmployeeEducationListDTO>>> Handle(GetEmployeeEducationListQuery request
        , CancellationToken cancellationToken)
    {
        var employeeEducationList = await _repository.GetAllAsync(cancellationToken);
        var dtos = _mapper.Map<IReadOnlyList<EmployeeEducationListDTO>>(employeeEducationList);

        return Result<IReadOnlyList<EmployeeEducationListDTO>>.Success(dtos);
    }
}
