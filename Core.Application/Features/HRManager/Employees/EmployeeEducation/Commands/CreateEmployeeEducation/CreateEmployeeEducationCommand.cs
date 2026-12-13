using Core.Application.DTOs.HR.Employees.EmployeeEducation;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.CreateEmployeeEducation;

public  class CreateEmployeeEducationCommand : IRequest<Result<Guid>>
{
    public CreateEmployeeEducationDTO CreateEmployeeEducationDTO { get; set; } = null!;
}

