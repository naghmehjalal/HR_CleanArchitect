using Core.Application.DTOs.HR.Qualifications.Education;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation
{
    public class UpdateEducationCommand :IRequest<Result>
    {
        public Guid Id { get; set; }
        public UpdateEducationDTO UpdateEducationDTO { get; set; } = null!;
    }
}
