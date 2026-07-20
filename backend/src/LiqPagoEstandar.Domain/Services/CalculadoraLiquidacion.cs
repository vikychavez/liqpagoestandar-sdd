namespace LiqPagoEstandar.Domain.Services;

/// <summary>
/// Fórmulas de liquidación de un Personal para un período (RF-020 a RF-029). Cada
/// método es una función pura para que las fórmulas regulatorias sean verificables
/// de forma aislada, con los porcentajes/multiplicadores como parámetros (RF-028) en
/// vez de constantes fijas.
/// </summary>
public static class CalculadoraLiquidacion
{
    /// <summary>RF-020 / AC-28: horas mensuales de la categoría × valor hora.</summary>
    public static decimal SueldoBasicoNormal(decimal horasMensuales, decimal valorHora) =>
        horasMensuales * valorHora;

    /// <summary>RF-021 / AC-29: horas normales trabajadas (Novedades) × valor hora.</summary>
    public static decimal TotalHorasNormales(decimal horasNormalesTrabajadas, decimal valorHora) =>
        horasNormalesTrabajadas * valorHora;

    /// <summary>RF-022 / AC-30: años completos entre la fecha de ingreso y la fecha actual.</summary>
    public static int AntiguedadEnAnios(DateOnly fechaIngreso, DateOnly fechaActual)
    {
        var anios = fechaActual.Year - fechaIngreso.Year;
        var aniversario = fechaIngreso.AddYears(anios);
        if (aniversario > fechaActual)
        {
            anios--;
        }

        return Math.Max(anios, 0);
    }

    /// <summary>RF-023 / AC-31: (SueldoBasicoNormal × PorcentajeAntiguedad) × años.</summary>
    public static decimal ItemAntiguedad(decimal sueldoBasicoNormal, int aniosAntiguedad, decimal porcentajeAntiguedad) =>
        sueldoBasicoNormal * porcentajeAntiguedad * aniosAntiguedad;

    /// <summary>
    /// RF-024 / AC-32: (SueldoBasicoNormal + Antigüedad) × PorcentajeZonaDesfavorable,
    /// solo si la provincia del Personal está activa en Zona Desfavorable.
    /// </summary>
    public static decimal ItemZonaDesfavorable(
        decimal sueldoBasicoNormal, decimal itemAntiguedad, decimal porcentajeZonaDesfavorable, bool provinciaActiva) =>
        provinciaActiva ? (sueldoBasicoNormal + itemAntiguedad) * porcentajeZonaDesfavorable : 0m;

    /// <summary>RF-025 / AC-33: valor hora base × MultiplicadorHorasExtra × cantidad de horas extra.</summary>
    public static decimal ItemHorasExtra(decimal valorHoraBase, decimal multiplicadorHorasExtra, decimal cantidadHorasExtra) =>
        valorHoraBase * multiplicadorHorasExtra * cantidadHorasExtra;

    /// <summary>RF-026 / AC-34: valor hora base × MultiplicadorFeriados × cantidad de horas en feriados.</summary>
    public static decimal ItemFeriados(decimal valorHoraBase, decimal multiplicadorFeriados, decimal cantidadHorasFeriados) =>
        valorHoraBase * multiplicadorFeriados * cantidadHorasFeriados;

    /// <summary>RF-027 / AC-35: suma de los cinco ítems.</summary>
    public static decimal TotalAPagar(
        decimal totalHorasNormales, decimal itemHorasExtra, decimal itemAntiguedad, decimal itemFeriados, decimal itemZonaDesfavorable) =>
        totalHorasNormales + itemHorasExtra + itemAntiguedad + itemFeriados + itemZonaDesfavorable;
}
