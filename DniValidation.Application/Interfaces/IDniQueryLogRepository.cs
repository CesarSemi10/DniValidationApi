using DniValidation.Domain.Entities;

namespace DniValidation.Application.Interfaces
{
    public interface IDniQueryLogRepository
    {
        Task AddAsync(DniQueryLog log);
    }
}