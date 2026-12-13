using Core.Application.Contracts;

namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;

public class DeleteEducationCommandHandler(
    IEducationRepository repository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEducationCommand, Result>
{
    public async Task<Result> Handle(
        DeleteEducationCommand request, CancellationToken cancellationToken)
    {
        var education = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (education is null)
            return Result.Failure(Error.NotFoundById("Education", request.Id));

        if (await repository.HasEmployeesAsync(request.Id, cancellationToken))
            return Result.Failure(
                Error.Conflict("Education", "این مدرک تحصیلی به کارمندان مرتبط است و قابل حذف نیست."));

        await repository.DeleteAsync(education, cancellationToken);
        await unitOfWork.SaveAsync(cancellationToken);

        return Result.Success();
    }
}