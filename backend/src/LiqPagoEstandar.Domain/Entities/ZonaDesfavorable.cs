namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Provincia sobre la que aplica el recargo de zona desfavorable (RF-013 a RF-015,
/// FR-020). Al pasar a inactiva, el ítem deja de aplicarse en cálculos posteriores
/// sin afectar resúmenes ya generados.
/// </summary>
public class ZonaDesfavorable
{
    public Guid Id { get; private set; }
    public string Provincia { get; private set; } = string.Empty;
    public bool Activo { get; private set; } = true;

    private ZonaDesfavorable()
    {
    }

    public ZonaDesfavorable(string provincia)
    {
        Id = Guid.NewGuid();
        Provincia = provincia;
    }

    public void ActualizarNombre(string provincia)
    {
        Provincia = provincia;
    }

    public void DarDeBaja()
    {
        Activo = false;
    }
}
