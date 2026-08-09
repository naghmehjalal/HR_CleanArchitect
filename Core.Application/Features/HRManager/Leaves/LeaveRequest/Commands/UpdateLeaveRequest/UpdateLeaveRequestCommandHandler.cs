using Core.Application.Contracts;
namespace Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;

public class UpdateLeaveRequestCommandHandler : IRequestHandler<UpdateLeaveRequestCommand, Result>
{
    private readonly ILeaveRequestRepository _repository;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateLeaveRequestCommandHandler(ILeaveRequestRepository repository,
        IMapper mapper, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateLeaveRequestCommandValidation();
        var validatorResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validatorResult.IsValid)
        {
            return Result<Guid>.Failure(
              Error.Validation("UpdateLeaveRequestCommand", validatorResult));
            //return new BaseCommandResponse
            //return new BaseCommandResponse
            //{
            //    Success = false,
            //    Message = UpdateFailed,
            //    Errors = validatorResult.Errors
            //            .Select(x => x.ErrorMessage)
            //            .ToList()
            //};
        }

        var existingLeave = await _repository.GetByIdAsync(request.UpdateLeaveRequestDTO.Id);
        if (existingLeave == null)
        {
            return Result<Guid>.Failure(
                     Error.NotFound("UpdateLeaveRequestCommand", request.Id));
            //return new BaseCommandResponse
            //{
            //    Success = false,
            //    Message = NotFound
            //};
        }
        _mapper.Map(request.UpdateLeaveRequestDTO, existingLeave);
        await _unitOfWork.SaveAsync(cancellationToken);
        return Result<Guid>.Success();

        //return new BaseCommandResponse
        //{
        //    Success = true,
        //    Message = UpdateSuccess,
        //    Id = existingLeave.Id
        //};
    }
}
