using System.Net;
using System.Net.Mail;
using LiqPagoEstandar.Application.Resumenes;
using Microsoft.Extensions.Configuration;

namespace LiqPagoEstandar.Infrastructure.Email;

/// <summary>
/// Envía el resumen de pago por SMTP (RF-034). Host/puerto/usuario/contraseña se
/// leen de configuración (backend/.env en desarrollo), nunca hardcodeados
/// (Principio IV).
/// </summary>
public class SmtpEmailSender : IEmailSender
{
    private readonly IConfiguration _configuration;

    public SmtpEmailSender(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task EnviarResumenAsync(
        string clienteEmail, string clienteNombre, IEnumerable<ResumenPdf> adjuntos, int anio, int mes)
    {
        var host = _configuration["Smtp:Host"] ?? throw new InvalidOperationException("Falta configurar Smtp:Host");
        var port = _configuration.GetValue("Smtp:Port", 587);
        var user = _configuration["Smtp:User"] ?? throw new InvalidOperationException("Falta configurar Smtp:User");
        var password = _configuration["Smtp:Password"] ?? throw new InvalidOperationException("Falta configurar Smtp:Password");

        using var client = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(user, password),
            EnableSsl = true
        };

        using var mensaje = new MailMessage
        {
            From = new MailAddress(user),
            Subject = $"Resumen de pago {mes:00}/{anio}",
            Body = $"Estimado/a {clienteNombre},\n\nAdjuntamos el resumen de pago de su personal a cargo " +
                   $"correspondiente a {mes:00}/{anio}."
        };
        mensaje.To.Add(clienteEmail);

        foreach (var adjunto in adjuntos)
        {
            mensaje.Attachments.Add(new Attachment(new MemoryStream(adjunto.Contenido), adjunto.NombreArchivo, "application/pdf"));
        }

        await client.SendMailAsync(mensaje);
    }
}
