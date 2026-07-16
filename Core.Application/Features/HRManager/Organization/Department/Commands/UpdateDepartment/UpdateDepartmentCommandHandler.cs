using AutoMapper;
using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using MediatR;
using static Core.Application.Responses.ResponseMessages;


namespace Core.Application.Features.HRManager.Organization.Department.Commands.UpdateDepartment
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, BaseCommandResponse>
    {
        private readonly IDepartmentRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateDepartmentCommandHandler(IDepartmentRepository repository, IMapper mapper,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {

            var validator = new UpdateDepartmentCommandValidator();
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

            var existingDepartment = await _repository.GetByIdAsync(request.UpdateDepartmentDTO.Id);
            if (existingDepartment == null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }

            _mapper.Map(request.UpdateDepartmentDTO, existingDepartment);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = UpdateSuccess,
                Id = existingDepartment.Id
            };
        }
    }
}
