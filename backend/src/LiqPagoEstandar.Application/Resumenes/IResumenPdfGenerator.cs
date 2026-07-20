namespace LiqPagoEstandar.Application.Resumenes;

public record ResumenPdfData(
    string PersonalNombreCompleto,
    string PersonalDni,
    string CategoriaNombre,
    decimal ValorHora,
    int Anio,
    int Mes,
    decimal TotalHorasNormales,
    decimal HorasExtraItem,
    decimal Antiguedad,
    decimal Feriados,
    decimal ZonaDesfavorable,
    decimal TotalAPagar);

public record ResumenPdf(byte[] Contenido, string NombreArchivo);

/// <summary>
/// Genera el PDF de un resumen de pago (RF-029, RF-031 a RF-033). Implementado en
/// Infrastructure para que Application no dependa de la librería de PDF concreta.
/// </summary>
public interface IResumenPdfGenerator
{
    ResumenPdf Generate(ResumenPdfData data);
}
