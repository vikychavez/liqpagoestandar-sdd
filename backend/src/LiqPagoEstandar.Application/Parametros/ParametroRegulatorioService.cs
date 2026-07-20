using LiqPagoEstandar.Application.Auth;
using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Parametros;

/// <summary>
/// Lee el conjunto vigente de parámetros regulatorios y su historial, y registra
/// cada modificación como una fila nueva con auditoría de quién y cuándo (RF-028,
/// RF-030, RF-030a).
/// </summary>
public class ParametroRegulatorioService
{
    private const string UsuarioSistemaNombre = "sistema";

    private readonly IParametroRegulatorioRepository _repository;
    private readonly IUsuarioRepository _usuarioRepository;

    public ParametroRegulatorioService(IParametroRegulatorioRepository repository, IUsuarioRepository usuarioRepository)
    {
        _repository = repository;
        _usuarioRepository = usuarioRepository;
    }

    public async Task<ParametrosResponse> GetAsync()
    {
        var vigente = await _repository.GetVigenteAsync();
        var historial = await _repository.GetHistorialAsync();

        var vigenteDto = await ToDtoAsync(vigente);
        var historialDtos = new List<ParametroVigenteDto>();
        foreach (var parametro in historial)
        {
            historialDtos.Add(await ToDtoAsync(parametro));
        }

        return new ParametrosResponse(vigenteDto, historialDtos);
    }

    public async Task<ParametroVigenteDto> ActualizarAsync(ParametroRegulatorioRequest request, Guid usuarioId)
    {
        var parametro = new ParametroRegulatorio(
            request.PorcentajeZonaDesfavorable,
            request.PorcentajeAntiguedad,
            request.MultiplicadorHorasExtra,
            request.MultiplicadorFeriados,
            usuarioId,
            DateTimeOffset.UtcNow);

        _repository.Add(parametro);
        await _repository.SaveChangesAsync();
        return await ToDtoAsync(parametro);
    }

    private async Task<ParametroVigenteDto> ToDtoAsync(ParametroRegulatorio parametro)
    {
        var nombreUsuario = UsuarioSistemaNombre;
        if (parametro.ModificadoPorUsuarioId != ParametroRegulatorio.UsuarioSistema)
        {
            var usuario = await _usuarioRepository.FindByIdAsync(parametro.ModificadoPorUsuarioId);
            nombreUsuario = usuario?.NombreUsuario ?? UsuarioSistemaNombre;
        }

        return new ParametroVigenteDto(
            parametro.PorcentajeZonaDesfavorable,
            parametro.PorcentajeAntiguedad,
            parametro.MultiplicadorHorasExtra,
            parametro.MultiplicadorFeriados,
            nombreUsuario,
            parametro.ModificadoEn);
    }
}
