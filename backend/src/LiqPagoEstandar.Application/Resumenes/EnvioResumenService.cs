using LiqPagoEstandar.Application.Clientes;
using LiqPagoEstandar.Application.Personal;
using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.Resumenes;

/// <summary>
/// Distribuye por correo el resumen de pago del período (RF-034, RF-035, RF-035a):
/// agrupa los ResumenDePago por Cliente, envía un correo por Cliente con el PDF de
/// cada Personal a cargo, excluye a los Clientes sin email, y si el envío a un
/// Cliente puntual falla, continúa con el resto del lote sin abortarlo.
/// </summary>
public class EnvioResumenService
{
    private readonly IResumenRepository _resumenRepository;
    private readonly IPersonalRepository _personalRepository;
    private readonly IClienteRepository _clienteRepository;
    private readonly ResumenService _resumenService;
    private readonly IEmailSender _emailSender;

    public EnvioResumenService(
        IResumenRepository resumenRepository,
        IPersonalRepository personalRepository,
        IClienteRepository clienteRepository,
        ResumenService resumenService,
        IEmailSender emailSender)
    {
        _resumenRepository = resumenRepository;
        _personalRepository = personalRepository;
        _clienteRepository = clienteRepository;
        _resumenService = resumenService;
        _emailSender = emailSender;
    }

    public async Task<EnvioResumenReporte> EnviarAsync(int anio, int mes)
    {
        var resumenes = await _resumenRepository.GetPorPeriodoAsync(anio, mes);
        if (resumenes.Count == 0)
        {
            throw new NotFoundException("No hay un resumen generado para ese período");
        }

        var resumenesPorCliente = new Dictionary<Guid, List<ResumenDePago>>();
        foreach (var resumen in resumenes)
        {
            var personal = await _personalRepository.FindByIdAsync(resumen.PersonalId);
            if (personal is null)
            {
                continue;
            }

            if (!resumenesPorCliente.TryGetValue(personal.ClienteId, out var lista))
            {
                lista = new List<ResumenDePago>();
                resumenesPorCliente[personal.ClienteId] = lista;
            }

            lista.Add(resumen);
        }

        var enviados = new List<Guid>();
        var excluidosSinEmail = new List<Guid>();
        var fallidos = new List<EnvioFallidoDto>();

        foreach (var (clienteId, resumenesCliente) in resumenesPorCliente)
        {
            var cliente = await _clienteRepository.FindByIdAsync(clienteId);
            if (cliente is null)
            {
                continue;
            }

            if (string.IsNullOrWhiteSpace(cliente.Email))
            {
                excluidosSinEmail.Add(clienteId);
                continue;
            }

            try
            {
                var adjuntos = new List<ResumenPdf>();
                foreach (var resumen in resumenesCliente)
                {
                    adjuntos.Add(await _resumenService.GetPdfAsync(anio, mes, resumen.PersonalId));
                }

                await _emailSender.EnviarResumenAsync(
                    cliente.Email, $"{cliente.Nombre} {cliente.Apellido}", adjuntos, anio, mes);

                foreach (var resumen in resumenesCliente)
                {
                    resumen.MarcarEnviado();
                }

                enviados.Add(clienteId);
            }
            catch (Exception ex)
            {
                foreach (var resumen in resumenesCliente)
                {
                    resumen.MarcarFallido();
                }

                fallidos.Add(new EnvioFallidoDto(clienteId, ex.Message));
            }
        }

        await _resumenRepository.SaveChangesAsync();

        return new EnvioResumenReporte(enviados, excluidosSinEmail, fallidos);
    }
}
