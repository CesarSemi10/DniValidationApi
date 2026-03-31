using DniValidation.Domain.Entities;

namespace DniValidation.Application.Interfaces
{
    public interface IDniCacheRepository
    {
        Task<DniCacheEntry?> GetByDniAsync(string dni);
        Task AddAsync(DniCacheEntry entry);
        Task RemoveExpiredAsync();
    }
}