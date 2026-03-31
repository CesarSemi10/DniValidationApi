using System.Text.Json.Serialization;

namespace DniValidation.Application.Models
{
    /// <summary>
    /// Wrapper de la respuesta de apiperu.dev
    /// </summary>
    public class ExternalDniResponse
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("data")]
        public ExternalDniData? Data { get; set; }
    }

    /// <summary>
    /// Datos del ciudadano devueltos por apiperu.dev
    /// </summary>
    public class ExternalDniData
    {
        [JsonPropertyName("numero")]
        public string Numero { get; set; } = string.Empty;

        [JsonPropertyName("nombre_completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [JsonPropertyName("nombres")]
        public string Nombres { get; set; } = string.Empty;

        [JsonPropertyName("apellido_paterno")]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [JsonPropertyName("apellido_materno")]
        public string ApellidoMaterno { get; set; } = string.Empty;
    }
}