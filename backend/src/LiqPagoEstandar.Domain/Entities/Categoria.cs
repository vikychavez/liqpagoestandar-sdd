namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Clasificación del Personal que determina su valor hora (RF-011 a RF-014).
/// </summary>
public class Categoria
{
    public Guid Id { get; private set; }
    public string Nombre { get; private set; } = string.Empty;
    public decimal ValorHoraConRetiro { get; private set; }
    public decimal ValorHoraSinRetiro { get; private set; }
    public bool Activo { get; private set; } = true;

    private Categoria()
    {
    }

    public Categoria(string nombre, decimal valorHoraConRetiro, decimal valorHoraSinRetiro)
    {
        Id = Guid.NewGuid();
        Nombre = nombre;
        ValorHoraConRetiro = valorHoraConRetiro;
        ValorHoraSinRetiro = valorHoraSinRetiro;
    }

    public void ActualizarValores(string nombre, decimal valorHoraConRetiro, decimal valorHoraSinRetiro)
    {
        Nombre = nombre;
        ValorHoraConRetiro = valorHoraConRetiro;
        ValorHoraSinRetiro = valorHoraSinRetiro;
    }

    public void DarDeBaja()
    {
        Activo = false;
    }
}
