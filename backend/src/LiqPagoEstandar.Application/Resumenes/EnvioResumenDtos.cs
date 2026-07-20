namespace LiqPagoEstandar.Application.Resumenes;

public record EnvioFallidoDto(Guid ClienteId, string Motivo);

public record EnvioResumenReporte(
    List<Guid> Enviados,
    List<Guid> ExcluidosSinEmail,
    List<EnvioFallidoDto> Fallidos);
