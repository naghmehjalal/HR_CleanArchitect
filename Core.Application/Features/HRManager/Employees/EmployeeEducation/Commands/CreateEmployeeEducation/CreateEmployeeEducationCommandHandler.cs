using Core.Application.Contracts;
using EmployeeEducationEntity = Core.Domain.Entities.Employees.EmployeeEducation;

namespace Core.Application.Features.HRManager.Employees.EmployeeEducation.Commands.CreateEmployeeEducation;

public class CreateEmployeeEducationCommandHandler(
    IEmployeeEducationRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateEmployeeEducationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateEmployeeEducationCommand request,
        CancellationToken cancellationToken)
    {
        var entity = mapper.Map<EmployeeEducationEntity>(request);

        await repository.CreateAsync(entity, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(entity.Id);
    }
}