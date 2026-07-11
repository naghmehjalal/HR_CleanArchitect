using Core.Application.DTOs.HR.Qualifications.Education;
using Core.Application.Responses;
using MediatR;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation
{
    public class CreateEducationCommand :IRequest<BaseCommandResponse>
    {
        public CreateEducationDTO CreateEducationDTO { get; set; } = null!;
    }
}
