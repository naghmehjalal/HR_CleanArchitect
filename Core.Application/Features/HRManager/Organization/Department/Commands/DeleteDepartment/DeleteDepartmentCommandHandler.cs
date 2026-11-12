using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;

public class DeleteDepartmentCommandHandler(
    IDepartmentRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteDepartmentCommand, Result>
{
    public async Task<Result> Handle(
        DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
            return Result.Failure(Error.NotFoundById("Department", request.Id));

        if (await repository.HasPositionsAsync(request.Id, cancellationToken))
            return Result.Failure(Error.Conflict(
                "Department.HasPositions", "این دپارتمان دارای سمت است و قابل حذف نیست."));

        await repository.DeleteAsync(department, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}