namespace LiqPagoEstandar.Application.Resumenes;

/// <summary>
/// Envía el correo con los PDF de un Cliente (RF-034). Implementado en
/// Infrastructure (SMTP real) para que Application no dependa del proveedor de
/// correo concreto; en tests se sustituye por un doble de prueba.
/// </summary>
public interface IEmailSender
{
    Task EnviarResumenAsync(string clienteEmail, string clienteNombre, IEnumerable<ResumenPdf> adjuntos, int anio, int mes);
}
