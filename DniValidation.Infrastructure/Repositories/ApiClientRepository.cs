using DniValidation.Domain.Entities;
using DniValidation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DniValidation.Infrastructure.Repositories
{
    public class ApiClientRepository
    {
        private readonly AppDbContext _context;

        public ApiClientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ApiClient?> GetByApiKeyAsync(string apiKey)
        {
            return await _context.ApiClients
                .FirstOrDefaultAsync(x => x.ApiKey == apiKey);
        }
    }
}
