namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree;

public class DeleteDegreeCommand : IRequest<Result>
{
    public Guid Id { get; set; }
}