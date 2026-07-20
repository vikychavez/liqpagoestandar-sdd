using LiqPagoEstandar.Application.Categorias;
using LiqPagoEstandar.Application.Novedades;
using LiqPagoEstandar.Application.Parametros;
using LiqPagoEstandar.Application.Personal;
using LiqPagoEstandar.Application.ZonasDesfavorables;
using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Enums;
using LiqPagoEstandar.Domain.Exceptions;
using LiqPagoEstandar.Domain.Services;

namespace LiqPagoEstandar.Application.Resumenes;

/// <summary>
/// Orquesta la generación del resumen de pago mensual (RF-003, RF-020 a RF-031,
/// RF-036): calcula, para todo el Personal activo del período, cada ítem con
/// CalculadoraLiquidacion y el ParametroRegulatorio vigente al momento de generar
/// (nunca retroactivo — SC-007). Regenerar un período reemplaza sus filas anteriores.
/// </summary>
public class ResumenService
{
    private readonly IResumenRepository _resumenRepository;
    private readonly IPersonalRepository _personalRepository;
    private readonly ICategoriaRepository _categoriaRepository;
    private readonly INovedadRepository _novedadRepository;
    private readonly IZonaDesfavorableRepository _zonaDesfavorableRepository;
    private readonly IParametroRegulatorioRepository _parametroRepository;
    private readonly IResumenPdfGenerator _pdfGenerator;

    public ResumenService(
        IResumenRepository resumenRepository,
        IPersonalRepository personalRepository,
        ICategoriaRepository categoriaRepository,
        INovedadRepository novedadRepository,
        IZonaDesfavorableRepository zonaDesfavorableRepository,
        IParametroRegulatorioRepository parametroRepository,
        IResumenPdfGenerator pdfGenerator)
    {
        _resumenRepository = resumenRepository;
        _personalRepository = personalRepository;
        _categoriaRepository = categoriaRepository;
        _novedadRepository = novedadRepository;
        _zonaDesfavorableRepository = zonaDesfavorableRepository;
        _parametroRepository = parametroRepository;
        _pdfGenerator = pdfGenerator;
    }

    public async Task<List<ResumenDePagoResponse>> GenerarAsync(int anio, int mes)
    {
        var vigente = await _parametroRepository.GetVigenteAsync();
        var personalActivo = await _personalRepository.GetTodosActivosAsync();
        var fechaActual = DateOnly.FromDateTime(DateTime.UtcNow);

        await _resumenRepository.EliminarPorPeriodoAsync(anio, mes);

        var resumenes = new List<ResumenDePago>();
        foreach (var personal in personalActivo)
        {
            var categoria = await _categoriaRepository.FindByIdAsync(personal.CategoriaId)
                ?? throw new NotFoundException($"Categoría no encontrada para el Personal {personal.Id}");

            var valorHora = personal.TipoRetiro == TipoRetiro.Con
                ? categoria.ValorHoraConRetiro
                : categoria.ValorHoraSinRetiro;

            var novedad = await _novedadRepository.FindAsync(personal.Id, anio, mes);
            var horasNormales = novedad?.HorasNormales ?? 0m;
            var horasFeriados = novedad?.HorasFeriados ?? 0m;
            var horasExtra = novedad?.HorasExtra ?? 0m;

            var sueldoBasicoNormal = CalculadoraLiquidacion.SueldoBasicoNormal(personal.HorasMensuales, valorHora);
            var totalHorasNormales = CalculadoraLiquidacion.TotalHorasNormales(horasNormales, valorHora);
            var aniosAntiguedad = CalculadoraLiquidacion.AntiguedadEnAnios(personal.FechaIngreso, fechaActual);
            var itemAntiguedad = CalculadoraLiquidacion.ItemAntiguedad(sueldoBasicoNormal, aniosAntiguedad, vigente.PorcentajeAntiguedad);

            var provinciaActiva = await _zonaDesfavorableRepository.ExisteProvinciaActivaAsync(personal.Provincia);
            var itemZonaDesfavorable = CalculadoraLiquidacion.ItemZonaDesfavorable(
                sueldoBasicoNormal, itemAntiguedad, vigente.PorcentajeZonaDesfavorable, provinciaActiva);

            var itemHorasExtra = CalculadoraLiquidacion.ItemHorasExtra(valorHora, vigente.MultiplicadorHorasExtra, horasExtra);
            var itemFeriados = CalculadoraLiquidacion.ItemFeriados(valorHora, vigente.MultiplicadorFeriados, horasFeriados);

            var totalAPagar = CalculadoraLiquidacion.TotalAPagar(
                totalHorasNormales, itemHorasExtra, itemAntiguedad, itemFeriados, itemZonaDesfavorable);

            resumenes.Add(new ResumenDePago(
                personal.Id, anio, mes, sueldoBasicoNormal, totalHorasNormales,
                itemAntiguedad, itemZonaDesfavorable, itemHorasExtra, itemFeriados, totalAPagar));
        }

        _resumenRepository.AddRange(resumenes);
        await _resumenRepository.SaveChangesAsync();

        return resumenes.Select(ToResponse).ToList();
    }

    public async Task<List<ResumenDePagoResponse>> GetPorPeriodoAsync(int anio, int mes)
    {
        var resumenes = await _resumenRepository.GetPorPeriodoAsync(anio, mes);
        if (resumenes.Count == 0)
        {
            throw new NotFoundException("No hay un resumen generado para ese período");
        }

        return resumenes.Select(ToResponse).ToList();
    }

    public async Task<ResumenPdf> GetPdfAsync(int anio, int mes, Guid personalId)
    {
        var resumenes = await _resumenRepository.GetPorPeriodoAsync(anio, mes);
        var resumen = resumenes.SingleOrDefault(r => r.PersonalId == personalId)
            ?? throw new NotFoundException("No hay un resumen generado para ese Personal en ese período");

        var personal = await _personalRepository.FindByIdAsync(personalId)
            ?? throw new NotFoundException("Personal no encontrado");
        var categoria = await _categoriaRepository.FindByIdAsync(personal.CategoriaId)
            ?? throw new NotFoundException("Categoría no encontrada");

        var valorHora = personal.TipoRetiro == TipoRetiro.Con
            ? categoria.ValorHoraConRetiro
            : categoria.ValorHoraSinRetiro;

        var data = new ResumenPdfData(
            $"{personal.Nombre} {personal.Apellido}",
            personal.Dni,
            categoria.Nombre,
            valorHora,
            anio,
            mes,
            resumen.TotalHorasNormales,
            resumen.HorasExtraItem,
            resumen.Antiguedad,
            resumen.Feriados,
            resumen.ZonaDesfavorable,
            resumen.TotalAPagar);

        return _pdfGenerator.Generate(data);
    }

    private static ResumenDePagoResponse ToResponse(ResumenDePago resumen) => new(
        resumen.PersonalId,
        resumen.Anio,
        resumen.Mes,
        resumen.SueldoBasicoNormal,
        resumen.TotalHorasNormales,
        resumen.Antiguedad,
        resumen.ZonaDesfavorable,
        resumen.HorasExtraItem,
        resumen.Feriados,
        resumen.TotalAPagar,
        resumen.EstadoEnvio);
}
