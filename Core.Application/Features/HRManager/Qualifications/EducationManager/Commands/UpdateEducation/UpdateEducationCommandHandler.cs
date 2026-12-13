using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;

public class UpdateEducationCommandHandler(
    IEducationRepository repository,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEducationCommand, Result>
{
    public async Task<Result> Handle(
        UpdateEducationCommand request, CancellationToken cancellationToken)
    {
        var education = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (education is null)
            return Result.Failure(Error.NotFoundById("Education", request.Id));

        var dto = request.UpdateEducationDTO;
        dto.Institute = dto.Institute.Trim();
        dto.FieldOfStudy = dto.FieldOfStudy.Trim();

        var exists = await repository.ExistsAsync(
            dto.Institute, dto.FieldOfStudy, cancellationToken, excludeId: request.Id);

        if (exists)
            return Result.Failure(
                Error.Conflict("Education", "این مؤسسه و رشته‌ی تحصیلی قبلاً ثبت شده است."));

        mapper.Map(dto, education);

        await repository.UpdateAsync(education, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}