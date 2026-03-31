using DniValidation.Infrastructure.Repositories;
using Microsoft.Extensions.Primitives;

namespace DniValidation.Api.Middleware
{
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiKeyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, ApiClientRepository repo)
        {
            if (!context.Request.Headers.TryGetValue("X-API-KEY", out var apiKey) || StringValues.IsNullOrEmpty(apiKey))
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("API Key missing");
                return;
            }

            var client = await repo.GetByApiKeyAsync(apiKey.ToString()!);

            if (client == null)
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            // Guardamos cliente en contexto
            context.Items["Client"] = client;

            await _next(context);
        }
    }
}
