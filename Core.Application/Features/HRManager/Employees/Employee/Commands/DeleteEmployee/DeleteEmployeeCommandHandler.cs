using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.DeleteEmployee;

public class DeleteEmployeeCommandHandler(
    IEmployeeRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEmployeeCommand, Result>
{
    public async Task<Result> Handle(
        DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
            return Result.Failure(Error.NotFoundById("Employee", request.Id));

        if (await repository.HasDependenciesAsync(request.Id, cancellationToken))
            return Result.Failure(Error.Conflict(
                "Employee.HasDependencies",
                "این کارمند دارای سمت یا درخواست مرخصی است و قابل حذف نیست."));

        await repository.DeleteAsync(employee, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}