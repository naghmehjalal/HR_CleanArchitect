namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;

public class DeleteEducationCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}