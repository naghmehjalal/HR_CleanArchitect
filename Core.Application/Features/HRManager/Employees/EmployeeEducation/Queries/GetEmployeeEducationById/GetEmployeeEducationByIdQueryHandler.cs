using Core.Application.DTOs.HR.Employees.EmployeeEducation;


namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationById;
public class GetEmployeeEducationByIdQueryHandler(IEmployeeEducationRepository repository, IMapper mapper)
    : IRequestHandler<GetEmployeeEducationByIdQuery, Result<EmployeeEducationDetailsDTO>>
{
   public async Task<Result<EmployeeEducationDetailsDTO>> Handle(GetEmployeeEducationByIdQuery request, CancellationToken cancellationToken)
    {
        var employeeEducation = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employeeEducation is null)
            return Result<EmployeeEducationDetailsDTO>.Failure(Error.NotFoundById("EmployeeEducation", request.Id));

       return Result<EmployeeEducationDetailsDTO>.Success(mapper.Map<EmployeeEducationDetailsDTO>(employeeEducation));

    }
}