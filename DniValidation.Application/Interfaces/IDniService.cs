using DniValidation.Application.Models;

namespace DniValidation.Application.Interfaces
{
    public interface IDniService
    {
        Task<DniResult> GetDniAsync(string dni);
    }
}
