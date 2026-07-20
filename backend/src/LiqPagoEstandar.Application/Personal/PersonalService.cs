using LiqPagoEstandar.Domain.Exceptions;

namespace LiqPagoEstandar.Application.Personal;

/// <summary>
/// Orquesta el alta, edición y baja de Personal (RF-015 a RF-019). Un alta con el
/// DNI de un Personal ya dado de baja crea un registro nuevo e independiente
/// (RF-017): la unicidad de DNI solo se valida entre Personal activo.
/// </summary>
public class PersonalService
{
    private readonly IPersonalRepository _repository;

    public PersonalService(IPersonalRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Domain.Entities.Personal>> GetActivosPorClienteAsync(Guid clienteId) =>
        _repository.GetActivosPorClienteAsync(clienteId);

    public async Task<Domain.Entities.Personal> AltaAsync(PersonalRequest request)
    {
        ValidarCamposObligatorios(request);

        if (await _repository.ExisteDniEntreActivosAsync(request.Dni!))
        {
            throw new ValidationException("El DNI ya existe en otro Personal activo", nameof(request.Dni));
        }

        var personal = new Domain.Entities.Personal(
            request.Dni!,
            request.ClienteId!.Value,
            request.FechaIngreso!.Value,
            request.Apellido!,
            request.Nombre!,
            request.Direccion!,
            request.Telefono!,
            request.CategoriaId!.Value,
            request.TipoRetiro!.Value,
            request.Provincia!,
            request.HorasMensuales!.Value);

        _repository.Add(personal);
        await _repository.SaveChangesAsync();
        return personal;
    }

    public async Task<Domain.Entities.Personal> EditarAsync(Guid id, PersonalRequest request)
    {
        ValidarCamposObligatorios(request);

        var personal = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Personal no encontrado");

        personal.ActualizarDatos(
            request.FechaIngreso!.Value,
            request.Apellido!,
            request.Nombre!,
            request.Direccion!,
            request.Telefono!,
            request.CategoriaId!.Value,
            request.TipoRetiro!.Value,
            request.Provincia!,
            request.HorasMensuales!.Value);

        await _repository.SaveChangesAsync();
        return personal;
    }

    public async Task BajaAsync(Guid id)
    {
        var personal = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Personal no encontrado");

        personal.DarDeBaja();
        await _repository.SaveChangesAsync();
    }

    private static void ValidarCamposObligatorios(PersonalRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Dni))
        {
            throw new ValidationException("El DNI es obligatorio", nameof(request.Dni));
        }

        if (request.ClienteId is null)
        {
            throw new ValidationException("El Cliente es obligatorio", nameof(request.ClienteId));
        }

        if (request.FechaIngreso is null)
        {
            throw new ValidationException("La fecha de ingreso es obligatoria", nameof(request.FechaIngreso));
        }

        if (string.IsNullOrWhiteSpace(request.Apellido))
        {
            throw new ValidationException("El apellido es obligatorio", nameof(request.Apellido));
        }

        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            throw new ValidationException("El nombre es obligatorio", nameof(request.Nombre));
        }

        if (string.IsNullOrWhiteSpace(request.Direccion))
        {
            throw new ValidationException("La dirección es obligatoria", nameof(request.Direccion));
        }

        if (string.IsNullOrWhiteSpace(request.Telefono))
        {
            throw new ValidationException("El teléfono es obligatorio", nameof(request.Telefono));
        }

        if (request.CategoriaId is null)
        {
            throw new ValidationException("La categoría es obligatoria", nameof(request.CategoriaId));
        }

        if (request.TipoRetiro is null)
        {
            throw new ValidationException("El tipo de retiro es obligatorio", nameof(request.TipoRetiro));
        }

        if (string.IsNullOrWhiteSpace(request.Provincia))
        {
            throw new ValidationException("La provincia es obligatoria", nameof(request.Provincia));
        }

        if (request.HorasMensuales is null)
        {
            throw new ValidationException("Las horas mensuales son obligatorias", nameof(request.HorasMensuales));
        }
    }
}
