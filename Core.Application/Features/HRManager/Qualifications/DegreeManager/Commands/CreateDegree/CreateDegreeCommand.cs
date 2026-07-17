using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.CreateDegree;

public class CreateDegreeCommand : IRequest<BaseCommandResponse>
{
    public CreateDegreeDTO CreateDegreeDTO { get; set; } = null!;
}
