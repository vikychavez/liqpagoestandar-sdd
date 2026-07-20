namespace LiqPagoEstandar.Application.Categorias;

public record CategoriaRequest(string? Nombre, decimal? ValorHoraConRetiro, decimal? ValorHoraSinRetiro);

public record CategoriaResponse(Guid Id, string Nombre, decimal ValorHoraConRetiro, decimal ValorHoraSinRetiro, bool Activo);
