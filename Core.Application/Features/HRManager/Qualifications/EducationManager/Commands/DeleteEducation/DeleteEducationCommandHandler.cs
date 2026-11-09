using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.DeleteEducation;

public class DeleteEducationCommandHandler : IRequestHandler<DeleteEducationCommand, Result>
{
    private readonly IEducationRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteEducationCommandHandler(IEducationRepository repository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(DeleteEducationCommand request, CancellationToken cancellationToken)
    {
        //var validator = new DeleteEducationCommandValidator();
        //var validationResult = await validator.ValidateAsync(
        //    request,
        //    cancellationToken);

        //if (!validationResult.IsValid)
        //    return Result.Failure(Error.Validation("DeleteEducationCommand", validationResult));

        var existingEducation = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingEducation is null)
            return Result.Failure(Error.NotFoundById("DeleteEducationCommand", request.Id));

        await _repository.DeleteAsync(existingEducation, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
    }
}
