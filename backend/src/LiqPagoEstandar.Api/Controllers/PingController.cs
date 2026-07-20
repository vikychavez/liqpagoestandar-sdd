using Microsoft.AspNetCore.Mvc;

namespace LiqPagoEstandar.Api.Controllers;

/// <summary>
/// Endpoint mínimo protegido por la política de autorización por defecto (T020), usado
/// para verificar que el guard de sesión y el guard de Angular funcionan de punta a
/// punta, sin depender de que ya exista un controlador de negocio (Historias 3+).
/// </summary>
[ApiController]
[Route("api/ping")]
public class PingController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(new { mensaje = "pong" });
}
