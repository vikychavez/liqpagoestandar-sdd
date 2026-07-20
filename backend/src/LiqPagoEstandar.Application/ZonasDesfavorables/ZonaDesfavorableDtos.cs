namespace LiqPagoEstandar.Application.ZonasDesfavorables;

public record ZonaDesfavorableRequest(string? Provincia);

public record ZonaDesfavorableResponse(Guid Id, string Provincia, bool Activo);
