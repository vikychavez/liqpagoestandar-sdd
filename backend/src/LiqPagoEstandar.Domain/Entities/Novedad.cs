namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Registro mensual de horas de un Personal (RF-016 a RF-019, RF-021, RF-021a).
/// Única por (PersonalId, Anio, Mes); se comporta como upsert desde la capa de
/// aplicación (ver Application.Novedades.NovedadService).
/// </summary>
public class Novedad
{
    public const decimal MaxHorasMensuales = 744;

    public Guid Id { get; private set; }
    public Guid PersonalId { get; private set; }
    public int Anio { get; private set; }
    public int Mes { get; private set; }
    public decimal HorasNormales { get; private set; }
    public decimal HorasFeriados { get; private set; }
    public decimal HorasExtra { get; private set; }

    private Novedad()
    {
    }

    public Novedad(Guid personalId, int anio, int mes, decimal horasNormales, decimal horasFeriados, decimal horasExtra)
    {
        Id = Guid.NewGuid();
        PersonalId = personalId;
        Anio = anio;
        Mes = mes;
        HorasNormales = horasNormales;
        HorasFeriados = horasFeriados;
        HorasExtra = horasExtra;
    }

    public void ActualizarHoras(decimal horasNormales, decimal horasFeriados, decimal horasExtra)
    {
        HorasNormales = horasNormales;
        HorasFeriados = horasFeriados;
        HorasExtra = horasExtra;
    }

    public static bool EsRangoValido(decimal horas) => horas >= 0 && horas <= MaxHorasMensuales;
}
