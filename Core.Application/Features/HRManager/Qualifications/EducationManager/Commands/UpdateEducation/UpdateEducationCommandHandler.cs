using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;

public class UpdateEducationCommandHandler(
    IEducationRepository repository,
    IDegreeRepository degreeRepository,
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

        if (await degreeRepository.GetByIdAsync(dto.DegreeId, cancellationToken) is null)
            return Result.Failure(Error.NotFoundById("Degree", dto.DegreeId));

        mapper.Map(dto, education);

        await repository.UpdateAsync(education, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}