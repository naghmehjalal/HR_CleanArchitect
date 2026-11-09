using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Qualifications.EducationManager.Commands.UpdateEducation;
public class UpdateEducationCommandHandler : IRequestHandler<UpdateEducationCommand, Result>
{
    private readonly IEducationRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateEducationCommandHandler(IEducationRepository repository
        , IMapper mapper
        , IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<Result> Handle(UpdateEducationCommand request, CancellationToken cancellationToken)
    {
        //var validator = new UpdateEducationCommandValidator();
        //var validationResult = await validator.ValidateAsync(request, cancellationToken);

        //if (!validationResult.IsValid)
        //    return Result<Guid>.Failure(Error.Validation("UpdateEducationCommand", validationResult));

        var existingEducation = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingEducation == null)
            return Result<Guid>.Failure(Error.NotFoundById("UpdateEducationCommand", request.Id));

        _mapper.Map(request.UpdateEducationDTO, existingEducation);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result<Guid>.Success();
    }
}
