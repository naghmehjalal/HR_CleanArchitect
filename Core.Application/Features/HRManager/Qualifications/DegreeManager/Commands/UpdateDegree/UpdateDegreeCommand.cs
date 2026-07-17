using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree
{
    public class UpdateDegreeCommand : IRequest<BaseCommandResponse>
    {
        public UpdateDegreeDTO UpdateDegreeDTO { get; set; } = null!;
    }
}
