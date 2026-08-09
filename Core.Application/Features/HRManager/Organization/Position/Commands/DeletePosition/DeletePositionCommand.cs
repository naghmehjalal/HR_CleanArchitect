namespace Core.Application.Features.HRManager.Organization.Position.Commands.DeletePosition
{
    public class DeletePositionCommand : IRequest<Result>
    {
        public Guid Id { get; set; }
    }
}
