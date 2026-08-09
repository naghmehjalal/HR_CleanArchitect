using Core.Application.DTOs.HR.Qualifications.Degree;

namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.UpdateDegree
{
    public class UpdateDegreeCommand : IRequest<Result>
    {
        public Guid Id { get; set; }
        public UpdateDegreeDTO UpdateDegreeDTO { get; set; } = null!;
    }
}
