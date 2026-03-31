using DniValidation.Application.Interfaces;
using DniValidation.Domain.Entities;

namespace DniValidation.Application.Services
{
    public class LoggingService : ILoggingService
    {
        private readonly IDniQueryLogRepository _repository;

        public LoggingService(IDniQueryLogRepository repository)
        {
            _repository = repository;
        }

        public async Task LogAsync(string dni, int clientId)
        {
            var log = new DniQueryLog
            {
                Id = Guid.NewGuid(),
                Dni = dni,
                Date = DateTime.UtcNow,
                ClientId = clientId
            };

            await _repository.AddAsync(log);
        }
    }
}
