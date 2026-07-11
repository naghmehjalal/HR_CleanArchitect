namespace Core.Application.Exceptions
{
    public class BadRequestException: ApplicationException
    {
        public string? Details { get; }
        public BadRequestException(string message) : base(message)
        {}
        public BadRequestException(string message, string details) : base(message)
        {
            Details = details;
        }
    }
}
