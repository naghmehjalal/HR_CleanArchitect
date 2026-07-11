using Core.Application.Contracts;
using Core.Application.Contracts.Persistence;
using Core.Application.Responses;
using MediatR;
using static Core.Application.Responses.ResponseMessages;
namespace Core.Application.Features.HRManager.Qualifications.DegreeManager.Commands.DeleteDegree
{
    public class DeleteDegreeCommandHandler : IRequestHandler<DeleteDegreeCommand, BaseCommandResponse>
    {

        private readonly IDegreeRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteDegreeCommandHandler(IDegreeRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
           _unitOfWork = unitOfWork;
        }

        public async Task<BaseCommandResponse> Handle(DeleteDegreeCommand request, CancellationToken cancellationToken)
        {
            var validator = new DeleteDegreeCommandValidator();

            var validationResult = await validator.ValidateAsync(
                request,
                cancellationToken);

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
            var existingDegree = await _repository.GetByIdAsync(request.Id, cancellationToken);
            if (existingDegree is null)
            {
                return new BaseCommandResponse
                {
                    Success = false,
                    Message = NotFound
                };
            }
            await _repository.DeleteAsync(existingDegree, cancellationToken);
            await _unitOfWork.SaveAsync(cancellationToken);
            return new BaseCommandResponse
            {
                Success = true,
                Message = DeleteSuccess,
                Id = existingDegree.Id
            };

        }
    }
}
