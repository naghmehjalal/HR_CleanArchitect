using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment;
public class UpdateDepartmentCommandHandler(
    IDepartmentRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateDepartmentCommand, Result>
{
    public async Task<Result> Handle(
        UpdateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.UpdateDepartmentDTO;
        dto.Name = dto.Name.Trim();

        var department = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (department is null)
            return Result.Failure(Error.NotFoundById("Department", request.Id));

        if (await repository.NameExistsAsync(dto.Name, request.Id, cancellationToken))
            return Result.Failure(Error.Conflict(
                "Department.NameExists", "دپارتمانی با این نام قبلاً ثبت شده است."));

        mapper.Map(dto, department);
        await unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
    }
}