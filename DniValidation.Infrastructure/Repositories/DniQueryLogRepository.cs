using DniValidation.Application.Interfaces;
using DniValidation.Domain.Entities;
using DniValidation.Infrastructure.Persistence;

namespace DniValidation.Infrastructure.Repositories
{
    public class DniQueryLogRepository : IDniQueryLogRepository
    {
        private readonly AppDbContext _context;

        public DniQueryLogRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DniQueryLog log)
        {
            await _context.DniQueryLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }
    }
}