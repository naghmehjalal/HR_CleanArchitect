using Core.Application.Contracts;
using static Core.Application.Responses.ResponseMessages;

namespace Core.Application.Features.HRManager.Employees.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeCommandHandler : IRequestHandler<UpdateEmployeeCommand, BaseCommandResponse>
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateEmployeeCommandHandler(IEmployeeRepository repository, IMapper mapper,
        IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(UpdateEmployeeCommand request, CancellationToken cancellationToken)
        {
            var validator = new UpdateEmployeeCommandValidator();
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

            var existingEmployee = await _repository.GetByIdAsync(request.UpdateEmployeeDTO.Id);
            if (existingEmployee == null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }

            _mapper.Map(request.UpdateEmployeeDTO, existingEmployee);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = UpdateSuccess,
                Id = existingEmployee.Id
            };
        }
    }
}
