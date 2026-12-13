using Core.Application.DTOs.HR.Employees.EmployeeEducation;
namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Queries.GetEmployeeEducationById;

public class GetEmployeeEducationByIdQuery: IRequest<Result<EmployeeEducationDetailsDTO>>
{
    public Guid Id { get; set; }
}
