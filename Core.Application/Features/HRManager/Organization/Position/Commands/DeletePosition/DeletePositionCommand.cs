namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition
{
    public class DeletePositionCommand : IRequest<BaseCommandResponse>
    {
        public Guid Id { get; set; }
    }
}
