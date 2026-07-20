using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.Novedades;

/// <summary>
/// Registra y modifica las novedades mensuales de un Personal (RF-016 a RF-019,
/// RF-021, RF-021a) mediante upsert: si no existe una Novedad para el período se
/// crea, si ya existe se actualiza.
/// </summary>
public class NovedadService
{
    private readonly INovedadRepository _repository;

    public NovedadService(INovedadRepository repository)
    {
        _repository = repository;
    }

    public Task<Novedad?> GetAsync(Guid personalId, int anio, int mes) => _repository.FindAsync(personalId, anio, mes);

    public async Task<Novedad> GuardarAsync(Guid personalId, int anio, int mes, NovedadRequest request)
    {
        ValidarRango(request.HorasNormales, nameof(request.HorasNormales));
        ValidarRango(request.HorasFeriados, nameof(request.HorasFeriados));
        ValidarRango(request.HorasExtra, nameof(request.HorasExtra));

        var novedad = await _repository.FindAsync(personalId, anio, mes);
        if (novedad is null)
        {
            novedad = new Novedad(personalId, anio, mes, request.HorasNormales!.Value, request.HorasFeriados!.Value, request.HorasExtra!.Value);
            _repository.Add(novedad);
        }
        else
        {
            novedad.ActualizarHoras(request.HorasNormales!.Value, request.HorasFeriados!.Value, request.HorasExtra!.Value);
        }

        await _repository.SaveChangesAsync();
        return novedad;
    }

    private static void ValidarRango(decimal? horas, string campo)
    {
        if (horas is null)
        {
            throw new ValidationException($"El campo {campo} es obligatorio", campo);
        }

        if (!Novedad.EsRangoValido(horas.Value))
        {
            throw new ValidationException(
                $"El campo {campo} debe estar entre 0 y {Novedad.MaxHorasMensuales} horas", campo);
        }
    }
}
