namespace Core.Application.Responses
{
    public class BaseCommandResponse
    {
        public BaseCommandResponse()
        {
            
        }
        public BaseCommandResponse(Guid id, bool success, string message, List<string> errors)
        {
            Id = id;
            Success = success;
            Message = message;
            Errors = errors;
        }

        public Guid Id { get; set; }
        public bool Success { get; set; }
        public string? Message { get; set; }
        public List<string>? Errors { get; set; }
    }
}
