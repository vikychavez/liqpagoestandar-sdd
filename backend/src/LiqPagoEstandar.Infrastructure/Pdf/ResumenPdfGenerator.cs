using LiqPagoEstandar.Application.Resumenes;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace LiqPagoEstandar.Infrastructure.Pdf;

/// <summary>
/// Genera el PDF del resumen de pago de un Personal (RF-029, RF-031 a RF-033):
/// encabezado con nombre/DNI/categoría/valor hora, detalle de cada ítem y el total
/// a pagar, con el nombre de archivo incluyendo personal + mes + año.
/// </summary>
public class ResumenPdfGenerator : IResumenPdfGenerator
{
    public ResumenPdf Generate(ResumenPdfData data)
    {
        var documento = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(11));

                page.Header().Column(header =>
                {
                    header.Item().Text($"Resumen de pago — {data.Mes:00}/{data.Anio}").FontSize(16).Bold();
                    header.Item().Text($"Nombre: {data.PersonalNombreCompleto}");
                    header.Item().Text($"DNI: {data.PersonalDni}");
                    header.Item().Text($"Categoría: {data.CategoriaNombre}");
                    header.Item().Text($"Valor hora: {data.ValorHora:0}");
                });

                page.Content().Column(body =>
                {
                    body.Item().PaddingTop(15).Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        void Fila(string etiqueta, decimal valor)
                        {
                            table.Cell().Text(etiqueta);
                            table.Cell().AlignRight().Text(valor.ToString("0"));
                        }

                        Fila("Horas normales", data.TotalHorasNormales);
                        Fila("Horas extra", data.HorasExtraItem);
                        Fila("Antigüedad", data.Antiguedad);
                        Fila("Feriados", data.Feriados);
                        Fila("Zona desfavorable", data.ZonaDesfavorable);
                    });

                    body.Item().PaddingTop(15).Text($"Total a pagar: {data.TotalAPagar:0}").FontSize(13).Bold();
                });
            });
        });

        var contenido = documento.GeneratePdf();
        var nombreArchivo = $"Resumen_{data.PersonalNombreCompleto.Replace(' ', '_')}_{data.Mes:00}_{data.Anio}.pdf";
        return new ResumenPdf(contenido, nombreArchivo);
    }
}
