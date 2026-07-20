using System.Net;
using System.Text.Json;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Api.Middleware;

/// <summary>
/// Traduce las excepciones de dominio a las respuestas HTTP estandarizadas descritas
/// en contracts/api-contracts.md (400/404/423). Cualquier otra excepción no prevista
/// se registra y responde 500 sin filtrar detalles internos.
/// </summary>
public class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            await WriteResponseAsync(context, HttpStatusCode.BadRequest, new { mensaje = ex.Message, campo = ex.Campo });
        }
        catch (NotFoundException ex)
        {
            await WriteResponseAsync(context, HttpStatusCode.NotFound, new { mensaje = ex.Message });
        }
        catch (AccountLockedException ex)
        {
            await WriteResponseAsync(context, (HttpStatusCode)423, new { mensaje = ex.Message, bloqueadoHasta = ex.BloqueadoHasta });
        }
        catch (UnauthorizedAccessException ex)
        {
            await WriteResponseAsync(context, HttpStatusCode.Unauthorized, new { mensaje = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error no controlado procesando {Path}", context.Request.Path);
            await WriteResponseAsync(context, HttpStatusCode.InternalServerError, new { mensaje = "Ocurrió un error inesperado" });
        }
    }

    private static Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, object body)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        return context.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}
