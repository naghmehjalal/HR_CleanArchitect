using Core.Application.Contracts;
using Core.Domain.Entities.Employees;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.DeleteEmployeeEducation;

public class DeleteEmployeeEducationCommandHandler(
IEmployeeEducationRepository repository,
IUnitOfWork unitOfWork)
: IRequestHandler<DeleteEmployeeEducationCommand, Result>
{
    public async Task<Result> Handle(
       DeleteEmployeeEducationCommand request,
       CancellationToken cancellationToken)
    {
        var entity = await repository.GetByIdAsync(request.Id, cancellationToken);

        if (entity is null)
                return Result.Failure(Error.NotFoundById("EmployeeEducation", request.Id));

        await repository.DeleteAsync(entity, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}
