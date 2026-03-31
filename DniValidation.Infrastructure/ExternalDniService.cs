using DniValidation.Application.Interfaces;
using DniValidation.Application.Models;
using System.Net.Http.Json;

namespace DniValidation.Infrastructure
{
    public class ExternalDniService : IDniService
    {
        private readonly HttpClient _httpClient;

        public ExternalDniService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DniResult> GetDniAsync(string dni)
        {
            try
            {
                // POST con el DNI en el body como JSON
                var requestBody = new { dni };

                var response = await _httpClient.PostAsJsonAsync(string.Empty, requestBody);

                if (!response.IsSuccessStatusCode)
                    return new DniResult { Success = false, Message = "Error al consultar la API externa." };

                var result = await response.Content.ReadFromJsonAsync<ExternalDniResponse>();

                if (result is null || !result.Success || result.Data is null)
                    return new DniResult { Success = false, Message = "DNI no encontrado en RENIEC." };

                return new DniResult
                {
                    Numero = result.Data.Numero,
                    Nombres = result.Data.Nombres,
                    ApellidoPaterno = result.Data.ApellidoPaterno,
                    ApellidoMaterno = result.Data.ApellidoMaterno,
                    NombreCompleto = result.Data.NombreCompleto,
                    Success = true
                };
            }
            catch (HttpRequestException ex)
            {
                return new DniResult { Success = false, Message = $"Error de conexión: {ex.Message}" };
            }
        }
    }
}
