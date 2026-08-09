using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.DeleteLeaveRequest;

public class DeleteLeaveRequestCommandHandler : IRequestHandler<DeleteLeaveRequestCommand, Result>
{
    private readonly ILeaveRequestRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteLeaveRequestCommandHandler(ILeaveRequestRepository repository,
        IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var validateor = new DeleteLeaveRequestCommandValidation();
        var validationResult = await validateor.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return Result.Failure(Error.Validation("DeleteLeaveRequestCommand", validationResult));
            //return new BaseCommandResponse
            //{
            //    Success = false,
            //    Message = ValidationFailed,
            //    Errors = validationResult.Errors
            //        .Select(x => x.ErrorMessage)
            //        .ToList()
            //};
        }
        var existingLeave = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingLeave is null)
        {
            return Result.Failure(Error.NotFound("DeleteLeaveRequestCommand", request.Id));
            //return new BaseCommandResponse
            //{
            //    Success = false,
            //    Message = NotFound
            //};
        }

        await _repository.DeleteAsync(existingLeave, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result.Success();
        //return new BaseCommandResponse
        //{
        //    Success = true,
        //    Message = DeleteSuccess,
        //    Id = existingLeave.Id
        //};
    }
}
