using Core.Application.DTOs.HR.Employees.EmployeePosition;
using Core.Application.Exceptions;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Queries.GetEmployeePositionById;

public class GetEmployeePositionByIdQueryHandler : IRequestHandler<GetEmployeePositionByIdQuery, EmployeePositionDetailsDTO>
{
    private readonly IEmployeePositionRepository _repository;
    private readonly IMapper _mapper;

    public GetEmployeePositionByIdQueryHandler(IEmployeePositionRepository repository
        , IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }
    public async Task<EmployeePositionDetailsDTO> Handle(GetEmployeePositionByIdQuery request, CancellationToken cancellationToken)
    {
        var employeePosition = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (employeePosition == null)
            throw new NotFoundException(nameof(EmployeePosition), request.Id);

        return _mapper.Map<EmployeePositionDetailsDTO>(employeePosition);
    }
}
