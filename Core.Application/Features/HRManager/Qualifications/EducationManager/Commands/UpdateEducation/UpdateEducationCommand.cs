using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation
{
    public class UpdateEducationCommand :IRequest<BaseCommandResponse>
    {
        public UpdateEducationDTO UpdateEducationDTO { get; set; } = null!;
    }
}
