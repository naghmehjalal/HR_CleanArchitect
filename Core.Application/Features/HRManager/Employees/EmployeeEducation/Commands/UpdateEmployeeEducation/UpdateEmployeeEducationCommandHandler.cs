using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.UpdateEmployeeEducation;

public class UpdateEmployeeEducationCommandHandler(
    IEmployeeRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEmployeeEducationCommand, Result>
{
    public async Task<Result> Handle(UpdateEmployeeEducationCommand request, CancellationToken cancellationToken)
    {
        var dto = request.UpdateEmployeeEducationDTO;

        var employee = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (employee is null)
            return Result.Failure(Error.NotFoundById("Employee", request.Id));

        mapper.Map(dto, employee);
        await unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
    }
}
