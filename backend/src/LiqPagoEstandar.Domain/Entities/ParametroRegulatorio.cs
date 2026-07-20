namespace LiqPagoEstandar.Domain.Entities;

/// <summary>
/// Valores configurables usados en los cálculos de liquidación (RF-028, RF-030,
/// RF-030a). Cada fila es una versión inmutable del conjunto de parámetros: un
/// cambio agrega una fila nueva en vez de mutar la anterior, formando el historial
/// de auditoría (quién y cuándo). Los cálculos siempre usan la fila con el
/// ModificadoEn más reciente ("vigente"), sin efecto retroactivo sobre resúmenes
/// ya generados con una versión anterior.
/// </summary>
public class ParametroRegulatorio
{
    /// <summary>Usado para sembrar la primera fila en la migración (T067), antes de que
    /// exista cualquier Usuario real que la haya modificado.</summary>
    public static readonly Guid UsuarioSistema = Guid.Empty;

    public Guid Id { get; private set; }
    public decimal PorcentajeZonaDesfavorable { get; private set; }
    public decimal PorcentajeAntiguedad { get; private set; }
    public decimal MultiplicadorHorasExtra { get; private set; }
    public decimal MultiplicadorFeriados { get; private set; }
    public Guid ModificadoPorUsuarioId { get; private set; }
    public DateTimeOffset ModificadoEn { get; private set; }

    private ParametroRegulatorio()
    {
    }

    public ParametroRegulatorio(
        decimal porcentajeZonaDesfavorable,
        decimal porcentajeAntiguedad,
        decimal multiplicadorHorasExtra,
        decimal multiplicadorFeriados,
        Guid modificadoPorUsuarioId,
        DateTimeOffset modificadoEn)
    {
        Id = Guid.NewGuid();
        PorcentajeZonaDesfavorable = porcentajeZonaDesfavorable;
        PorcentajeAntiguedad = porcentajeAntiguedad;
        MultiplicadorHorasExtra = multiplicadorHorasExtra;
        MultiplicadorFeriados = multiplicadorFeriados;
        ModificadoPorUsuarioId = modificadoPorUsuarioId;
        ModificadoEn = modificadoEn;
    }
}
