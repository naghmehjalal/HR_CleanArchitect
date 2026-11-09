using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
public class DeleteLeaveTypeCommandHandler : IRequestHandler<DeleteLeaveTypeCommand, Result>
{
    private readonly ILeaveTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteLeaveTypeCommandHandler(ILeaveTypeRepository repository,
        IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        //var validateor = new DeleteLeaveTypeCommandValidation();
        //var validationResult = await validateor.ValidateAsync(request);
        //if (!validationResult.IsValid)
        //    return Result.Failure(Error.Validation("DeleteLeaveTypeCommand", validationResult));

        var existingLeave = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingLeave is null)
            return Result.Failure(Error.NotFoundById("DeleteLeaveTypeCommand", request.Id));

        await _repository.DeleteAsync(existingLeave, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
    }
}
