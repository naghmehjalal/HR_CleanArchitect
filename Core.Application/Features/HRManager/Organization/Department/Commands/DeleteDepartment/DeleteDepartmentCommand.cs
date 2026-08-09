namespace Core.Application.Features.HRManager.Organization.Department.Commands.DeleteDepartment;
public class DeleteDepartmentCommand :IRequest<Result>
{
    public Guid Id { get; set; }
}
