namespace LiqPagoEstandar.Application.Parametros;

public record ParametroRegulatorioRequest(
    decimal PorcentajeZonaDesfavorable,
    decimal PorcentajeAntiguedad,
    decimal MultiplicadorHorasExtra,
    decimal MultiplicadorFeriados);

public record ParametroVigenteDto(
    decimal PorcentajeZonaDesfavorable,
    decimal PorcentajeAntiguedad,
    decimal MultiplicadorHorasExtra,
    decimal MultiplicadorFeriados,
    string ModificadoPor,
    DateTimeOffset ModificadoEn);

public record ParametrosResponse(ParametroVigenteDto Vigente, List<ParametroVigenteDto> Historial);
