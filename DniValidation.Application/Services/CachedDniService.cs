using DniValidation.Application.Interfaces;
using DniValidation.Application.Models;
using DniValidation.Domain.Entities;
using Microsoft.Extensions.Caching.Memory;

namespace DniValidation.Application.Services
{
    public class CachedDniService : IDniService
    {
        private readonly IDniService _externalService;
        private readonly IDniCacheRepository _cacheRepository;
        private readonly IMemoryCache _memoryCache;

        private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(24);

        public CachedDniService(
            IDniService externalService,
            IDniCacheRepository cacheRepository,
            IMemoryCache memoryCache)
        {
            _externalService = externalService;
            _cacheRepository = cacheRepository;
            _memoryCache = memoryCache;
        }

        public async Task<DniResult> GetDniAsync(string dni)
        {
            // Nivel 1: MemoryCache (más rápido)
            if (_memoryCache.TryGetValue(dni, out DniResult? memoryCached) && memoryCached is not null)
                return memoryCached;

            // Nivel 2: Base de datos (persistente)
            var dbCached = await _cacheRepository.GetByDniAsync(dni);
            if (dbCached is not null)
            {
                var dbResult = MapToResult(dbCached);
                _memoryCache.Set(dni, dbResult, dbCached.ExpiresAt - DateTime.UtcNow);
                return dbResult;
            }

            // Nivel 3: API externa
            var result = await _externalService.GetDniAsync(dni);

            if (result.Success)
            {
                // Guardar en BD
                var entry = new DniCacheEntry
                {
                    Id = Guid.NewGuid(),
                    Dni = result.Numero,
                    Nombres = result.Nombres,
                    ApellidoPaterno = result.ApellidoPaterno,
                    ApellidoMaterno = result.ApellidoMaterno,
                    NombreCompleto = result.NombreCompleto,
                    CreatedAt = DateTime.UtcNow,
                    ExpiresAt = DateTime.UtcNow.Add(CacheDuration)
                };

                await _cacheRepository.AddAsync(entry);

                // Guardar en memoria
                _memoryCache.Set(dni, result, CacheDuration);
            }

            return result;
        }

        private static DniResult MapToResult(DniCacheEntry entry)
        {
            return new DniResult
            {
                Numero = entry.Dni,
                Nombres = entry.Nombres,
                ApellidoPaterno = entry.ApellidoPaterno,
                ApellidoMaterno = entry.ApellidoMaterno,
                NombreCompleto = entry.NombreCompleto,
                Success = true
            };
        }
    }
}
