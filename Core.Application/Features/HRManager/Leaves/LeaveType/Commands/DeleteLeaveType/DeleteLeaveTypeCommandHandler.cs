using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;
namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.DeleteLeaveType;
public class DeleteLeaveTypeCommandHandler : IRequestHandler<DeleteLeaveTypeCommand, BaseCommandResponse>
{
    private readonly ILeaveTypeRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteLeaveTypeCommandHandler(ILeaveTypeRepository repository,
        IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BaseCommandResponse> Handle(DeleteLeaveTypeCommand request, CancellationToken cancellationToken)
    {
        var validateor = new DeleteLeaveTypeCommandValidation();
        var validationResult = await validateor.ValidateAsync(request);
        if (!validationResult.IsValid)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = ValidationFailed,
                Errors = validationResult.Errors
                    .Select(x => x.ErrorMessage)
                    .ToList()
            };
        }
        var existingLeave = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (existingLeave is null)
        {
            return new BaseCommandResponse
            {
                Success = false,
                Message = NotFound
            };
        }

        await _repository.DeleteAsync(existingLeave, cancellationToken);
        await _unitOfWork.SaveAsync(cancellationToken);
        return new BaseCommandResponse
        {
            Success = true,
            Message = DeleteSuccess,
            Id = existingLeave.Id
        };
    }
}
