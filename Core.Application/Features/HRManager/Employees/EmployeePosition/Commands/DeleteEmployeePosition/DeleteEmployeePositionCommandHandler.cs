using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Employees.EmployeePosition.Commands.DeleteEmployeePosition;
public class DeleteEmployeePositionCommandHandler(
    IEmployeePositionRepository employeePositionRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteEmployeePositionCommand, Result>
{
    public async Task<Result> Handle(
        DeleteEmployeePositionCommand request, CancellationToken cancellationToken)
    {
        var employeePosition = await employeePositionRepository.GetByIdAsync(
            request.Id, cancellationToken);
        if (employeePosition is null)
            return Result.Failure(Error.NotFoundById("EmployeePosition", request.Id));

        await employeePositionRepository.DeleteAsync(employeePosition, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}