using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee;

public class UpdateEmployeeCommandHandler(
    IEmployeeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEmployeeCommand, Result>
{
    public async Task<Result> Handle(
        UpdateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var dto = request.UpdateEmployeeDTO;

        var employee = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
            return Result.Failure(Error.NotFoundById("Employee", request.Id));

        dto.Email = string.IsNullOrWhiteSpace(dto.Email)
            ? null
            : dto.Email.Trim().ToLowerInvariant();

        if (dto.Email is not null &&
            await repository.EmailExistsAsync(dto.Email, request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("Employee.EmailExists", "کارمندی با این ایمیل قبلاً ثبت شده است."));

        mapper.Map(dto, employee);
        repository.SetOriginalRowVersion(employee, dto.RowVersion);

        await unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
    }
}