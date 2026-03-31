namespace DniValidation.Application.Interfaces
{
    public interface ILoggingService
    {
        Task LogAsync(string dni, int clientId);
    }
}