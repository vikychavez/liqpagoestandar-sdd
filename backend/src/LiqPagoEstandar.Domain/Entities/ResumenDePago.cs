namespace LiqPagoEstandar.Domain.Entities;

public enum EstadoEnvio
{
    Pendiente,
    Enviado,
    Fallido
}

/// <summary>
/// Resultado calculado para un Personal en un período (RF-020 a RF-029, RF-036).
/// Único por (PersonalId, Anio, Mes); regenerar el resumen de un período reemplaza
/// las filas existentes de ese mismo período (ver ResumenService).
/// </summary>
public class ResumenDePago
{
    public Guid Id { get; private set; }
    public Guid PersonalId { get; private set; }
    public int Anio { get; private set; }
    public int Mes { get; private set; }
    public decimal SueldoBasicoNormal { get; private set; }
    public decimal TotalHorasNormales { get; private set; }
    public decimal Antiguedad { get; private set; }
    public decimal ZonaDesfavorable { get; private set; }
    public decimal HorasExtraItem { get; private set; }
    public decimal Feriados { get; private set; }
    public decimal TotalAPagar { get; private set; }
    public EstadoEnvio EstadoEnvio { get; private set; } = EstadoEnvio.Pendiente;

    private ResumenDePago()
    {
    }

    public ResumenDePago(
        Guid personalId,
        int anio,
        int mes,
        decimal sueldoBasicoNormal,
        decimal totalHorasNormales,
        decimal antiguedad,
        decimal zonaDesfavorable,
        decimal horasExtraItem,
        decimal feriados,
        decimal totalAPagar)
    {
        Id = Guid.NewGuid();
        PersonalId = personalId;
        Anio = anio;
        Mes = mes;
        SueldoBasicoNormal = sueldoBasicoNormal;
        TotalHorasNormales = totalHorasNormales;
        Antiguedad = antiguedad;
        ZonaDesfavorable = zonaDesfavorable;
        HorasExtraItem = horasExtraItem;
        Feriados = feriados;
        TotalAPagar = totalAPagar;
    }

    public void MarcarEnviado()
    {
        EstadoEnvio = EstadoEnvio.Enviado;
    }

    public void MarcarFallido()
    {
        EstadoEnvio = EstadoEnvio.Fallido;
    }
}
