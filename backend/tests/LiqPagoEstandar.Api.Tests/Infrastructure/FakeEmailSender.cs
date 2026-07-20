using LiqPagoEstandar.Application.Resumenes;

namespace LiqPagoEstandar.Api.Tests.Infrastructure;

/// <summary>
/// Doble de prueba de IEmailSender: nunca intenta SMTP real. Permite configurar qué
/// direcciones deben fallar, para testear FR-035a (fallo puntual no aborta el lote).
/// </summary>
public class FakeEmailSender : IEmailSender
{
    public List<string> EmailsEnviados { get; } = new();
    public HashSet<string> EmailsQueFallan { get; } = new();

    public Task EnviarResumenAsync(string clienteEmail, string clienteNombre, IEnumerable<ResumenPdf> adjuntos, int anio, int mes)
    {
        if (EmailsQueFallan.Contains(clienteEmail))
        {
            throw new InvalidOperationException($"Fallo simulado de SMTP para {clienteEmail}");
        }

        EmailsEnviados.Add(clienteEmail);
        return Task.CompletedTask;
    }
}
