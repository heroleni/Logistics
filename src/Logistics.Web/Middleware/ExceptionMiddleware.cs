using System.Text.Json;
using Logistics.Domain.Exceptions;

namespace Logistics.Web.Middleware;

// DomainException -> 409 en la API. En MVC, el controlador captura y muestra
// el error en la vista, así que este middleware cubre sobre todo el lado API.
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _log;
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> log) { _next = next; _log = log; }

    public async Task Invoke(HttpContext ctx)
    {
        try { await _next(ctx); }
        catch (DomainException ex)
        {
            // Solo respondemos JSON si la ruta es de API; el MVC maneja lo suyo.
            if (ctx.Request.Path.StartsWithSegments("/api"))
            {
                _log.LogWarning(ex, "Regla de negocio");
                ctx.Response.StatusCode = StatusCodes.Status409Conflict;
                ctx.Response.ContentType = "application/json";
                await ctx.Response.WriteAsync(JsonSerializer.Serialize(new { code = "BusinessRuleViolation", message = ex.Message }));
            }
            else throw;
        }
    }
}
