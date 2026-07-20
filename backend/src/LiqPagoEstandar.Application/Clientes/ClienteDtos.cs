using LiqPagoEstandar.Domain.Enums;

namespace LiqPagoEstandar.Application.Clientes;

public record ClienteRequest(
    string? Dni,
    Sexo? Sexo,
    string? Apellido,
    string? Nombre,
    DateOnly? FechaNacimiento,
    string? Email,
    string? Telefono,
    string? Direccion);

public record ClienteResponse(
    Guid Id,
    string Dni,
    string Cuit,
    Sexo Sexo,
    string Apellido,
    string Nombre,
    DateOnly FechaNacimiento,
    string Email,
    string? Telefono,
    string? Direccion,
    bool Activo);
