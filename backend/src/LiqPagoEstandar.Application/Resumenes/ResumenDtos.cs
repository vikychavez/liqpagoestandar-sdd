using LiqPagoEstandar.Domain.Entities;

namespace LiqPagoEstandar.Application.Resumenes;

public record ResumenDePagoResponse(
    Guid PersonalId,
    int Anio,
    int Mes,
    decimal SueldoBasicoNormal,
    decimal TotalHorasNormales,
    decimal Antiguedad,
    decimal ZonaDesfavorable,
    decimal HorasExtraItem,
    decimal Feriados,
    decimal TotalAPagar,
    EstadoEnvio EstadoEnvio);
