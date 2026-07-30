using Core.Application.Contracts;
using Core.Application.Features.HRManager.Leaves.LeaveRequest.Commands.UpdateLeaveRequest;
using System;
using System.Collections.Generic;
using System.Text;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Leaves.LeaveType.Commands.UpdateLeaveType
{
    public class UpdateLeaveTypeCommandHandler : IRequestHandler<UpdateLeaveTypeCommand, BaseCommandResponse>
    {
        private readonly ILeaveTypeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateLeaveTypeCommandHandler(ILeaveTypeRepository repository,
            IMapper mapper, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(UpdateLeaveTypeCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateLeaveTypeCommandValidator();
            var validatorResult = await validator.ValidateAsync(request, cancellationToken);

            if (!validatorResult.IsValid)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = UpdateFailed,
                    Errors = validatorResult.Errors
                            .Select(x => x.ErrorMessage)
                            .ToList()
                };
            }

            var existingLeave = await _repository.GetByIdAsync(request.UpdateLeaveTypeDTO.Id);
            if (existingLeave == null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }
            _mapper.Map(request.UpdateLeaveTypeDTO, existingLeave);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = UpdateSuccess,
                Id = existingLeave.Id
            };
        }
    }
}
