using Core.Application.Contracts;
using DepartmentEntity = Core.Domain.Entities.Organization.Department;

namespace Core.Application.Features.HRManager.Organization.Department.Commands.CreateDepartment;

public class CreateDepartmentCommandHandler(
    IDepartmentRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateDepartmentCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateDepartmentDTO;
        dto.Name = dto.Name.Trim();

        if (await repository.NameExistsAsync(dto.Name, null, cancellationToken))
            return Error.Conflict("Department.NameExists", "دپارتمانی با این نام قبلاً ثبت شده است.");

        var department = mapper.Map<DepartmentEntity>(dto);
        await repository.CreateAsync(department, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return department.Id;
    }
}