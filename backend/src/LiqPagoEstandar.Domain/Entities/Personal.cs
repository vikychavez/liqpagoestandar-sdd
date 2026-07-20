using LiqPagoEstandar.Domain.Enums;

namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Persona empleada de casa de familia a cargo de un Cliente (RF-015 a RF-019). Un
/// alta con el DNI de un Personal dado de baja crea un registro nuevo e
/// independiente (RF-017); esta entidad no modela reactivación.
/// </summary>
public class Personal
{
    public Guid Id { get; private set; }
    public string Dni { get; private set; } = string.Empty;
    public Guid ClienteId { get; private set; }
    public DateOnly FechaIngreso { get; private set; }
    public string Apellido { get; private set; } = string.Empty;
    public string Nombre { get; private set; } = string.Empty;
    public string Direccion { get; private set; } = string.Empty;
    public string Telefono { get; private set; } = string.Empty;
    public Guid CategoriaId { get; private set; }
    public TipoRetiro TipoRetiro { get; private set; }
    public string Provincia { get; private set; } = string.Empty;

    /// <summary>Carga horaria mensual pactada (FR-015), insumo del Sueldo Básico Normal
    /// (FR-022) — distinta de las horas normales trabajadas de Novedades (FR-023).</summary>
    public decimal HorasMensuales { get; private set; }

    public bool Activo { get; private set; } = true;

    private Personal()
    {
    }

    public Personal(
        string dni,
        Guid clienteId,
        DateOnly fechaIngreso,
        string apellido,
        string nombre,
        string direccion,
        string telefono,
        Guid categoriaId,
        TipoRetiro tipoRetiro,
        string provincia,
        decimal horasMensuales)
    {
        Id = Guid.NewGuid();
        Dni = dni;
        ClienteId = clienteId;
        FechaIngreso = fechaIngreso;
        Apellido = apellido;
        Nombre = nombre;
        Direccion = direccion;
        Telefono = telefono;
        CategoriaId = categoriaId;
        TipoRetiro = tipoRetiro;
        Provincia = provincia;
        HorasMensuales = horasMensuales;
    }

    public void ActualizarDatos(
        DateOnly fechaIngreso,
        string apellido,
        string nombre,
        string direccion,
        string telefono,
        Guid categoriaId,
        TipoRetiro tipoRetiro,
        string provincia,
        decimal horasMensuales)
    {
        FechaIngreso = fechaIngreso;
        Apellido = apellido;
        Nombre = nombre;
        Direccion = direccion;
        Telefono = telefono;
        CategoriaId = categoriaId;
        TipoRetiro = tipoRetiro;
        Provincia = provincia;
        HorasMensuales = horasMensuales;
    }

    public void DarDeBaja()
    {
        Activo = false;
    }
}
