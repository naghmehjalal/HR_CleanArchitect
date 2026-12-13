using Core.Application.Contracts;
using EmployeeEntity = Core.Domain.Entities.Employees.Employee;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.CreateEmployee;

public class CreateEmployeeCommandHandler(
    IEmployeeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateEmployeeCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateEmployeeCommand request, CancellationToken ct)
    {
        var dto = request.CreateEmployeeDTO;
        dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLowerInvariant();

        if (dto.Email is not null && await repository.EmailExistsAsync(dto.Email, null, ct))
            return Error.Conflict("Employee.EmailExists", "کارمندی با این ایمیل قبلاً ثبت شده است.");

        var employee = mapper.Map<EmployeeEntity>(dto);
        await repository.CreateAsync(employee, ct);
        await unitOfWork.SaveAsync(ct);
        return Result<Guid>.Success(employee.Id);
    }
}