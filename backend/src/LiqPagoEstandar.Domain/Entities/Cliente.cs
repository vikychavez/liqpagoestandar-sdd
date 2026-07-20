using LiqPagoEstandar.Domain.Enums;

namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Persona del estudio contable con uno o más Personal a cargo (RF-004 a RF-006,
/// RF-033). El CUIT se calcula fuera de esta entidad (ver
/// Domain.Services.CuitCalculator) y se pasa ya resuelto al constructor: la entidad
/// no lo recalcula ni permite editarlo.
/// </summary>
public class Cliente
{
    public Guid Id { get; private set; }
    public string Dni { get; private set; } = string.Empty;
    public string Cuit { get; private set; } = string.Empty;
    public Sexo Sexo { get; private set; }
    public string Apellido { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public DateOnly FechaNacimiento { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string? Telefono { get; private set; }
    public string? Direccion { get; private set; }
    public bool Activo { get; private set; } = true;

    private Cliente()
    {
    }

    public Cliente(
        string dni,
        string cuit,
        Sexo sexo,
        string apellido,
        string nombre,
        DateOnly fechaNacimiento,
        string email,
        string? telefono,
        string? direccion)
    {
        Id = Guid.NewGuid();
        Dni = dni;
        Cuit = cuit;
        Sexo = sexo;
        Apellido = apellido;
        Nombre = nombre;
        FechaNacimiento = fechaNacimiento;
        Email = email;
        Telefono = telefono;
        Direccion = direccion;
    }

    public void ActualizarDatos(
        Sexo sexo,
        string apellido,
        string nombre,
        DateOnly fechaNacimiento,
        string email,
        string? telefono,
        string? direccion)
    {
        Sexo = sexo;
        Apellido = apellido;
        Nombre = nombre;
        FechaNacimiento = fechaNacimiento;
        Email = email;
        Telefono = telefono;
        Direccion = direccion;
    }

    public void DarDeBaja()
    {
        Activo = false;
    }
}
