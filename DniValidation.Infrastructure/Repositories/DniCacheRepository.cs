using DniValidation.Application.Interfaces;
using DniValidation.Domain.Entities;
using DniValidation.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DniValidation.Infrastructure.Repositories
{
    public class DniCacheRepository : IDniCacheRepository
    {
        private readonly AppDbContext _context;

        public DniCacheRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DniCacheEntry?> GetByDniAsync(string dni)
        {
            return await _context.DniCacheEntries
                .FirstOrDefaultAsync(x => x.Dni == dni && x.ExpiresAt > DateTime.UtcNow);
        }

        public async Task AddAsync(DniCacheEntry entry)
        {
            // Eliminar entrada anterior si existe
            var existing = await _context.DniCacheEntries
                .FirstOrDefaultAsync(x => x.Dni == entry.Dni);

            if (existing is not null)
                _context.DniCacheEntries.Remove(existing);

            await _context.DniCacheEntries.AddAsync(entry);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveExpiredAsync()
        {
            var expired = await _context.DniCacheEntries
                .Where(x => x.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync();

            if (expired.Count > 0)
            {
                _context.DniCacheEntries.RemoveRange(expired);
                await _context.SaveChangesAsync();
            }
        }
    }
}