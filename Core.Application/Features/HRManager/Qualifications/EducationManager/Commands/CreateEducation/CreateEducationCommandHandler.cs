using Core.Application.Contracts;
using Core.Domain.Entities.Qualifications;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.CreateEducation;

public class CreateEducationCommandHandler(
    IEducationRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateEducationCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(
        CreateEducationCommand request, CancellationToken cancellationToken)
    {
        var dto = request.CreateEducationDTO;
        dto.Institute = dto.Institute.Trim();
        dto.FieldOfStudy = dto.FieldOfStudy.Trim();

        var exists = await repository.ExistsAsync(
            dto.Institute, dto.FieldOfStudy, cancellationToken);

        if (exists)
            return Result<Guid>.Failure(
                Error.Conflict("Education", "این مؤسسه و رشته‌ی تحصیلی قبلاً ثبت شده است."));

        var education = mapper.Map<Education>(dto);

        await repository.CreateAsync(education, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result<Guid>.Success(education.Id);
    }
}