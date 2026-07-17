using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation
{
    public class CreateEducationCommand :IRequest<BaseCommandResponse>
    {
        public CreateEducationDTO CreateEducationDTO { get; set; } = null!;
    }
}
