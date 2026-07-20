namespace LiqPagoEstandar.Application.Novedades;

public record NovedadRequest(decimal? HorasNormales, decimal? HorasFeriados, decimal? HorasExtra);

public record NovedadResponse(Guid PersonalId, int Anio, int Mes, decimal HorasNormales, decimal HorasFeriados, decimal HorasExtra);
