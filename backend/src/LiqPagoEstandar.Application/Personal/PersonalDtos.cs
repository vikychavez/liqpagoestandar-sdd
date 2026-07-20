using LiqPagoEstandar.Domain.Enums;

namespace LiqPagoEstandar.Application.Personal;

public record PersonalRequest(
    string? Dni,
    Guid? ClienteId,
    DateOnly? FechaIngreso,
    string? Apellido,
    string? Nombre,
    string? Direccion,
    string? Telefono,
    Guid? CategoriaId,
    TipoRetiro? TipoRetiro,
    string? Provincia);

public record PersonalResponse(
    Guid Id,
    string Dni,
    Guid ClienteId,
    DateOnly FechaIngreso,
    string Apellido,
    string Nombre,
    string Direccion,
    string Telefono,
    Guid CategoriaId,
    TipoRetiro TipoRetiro,
    string Provincia,
    bool Activo);
