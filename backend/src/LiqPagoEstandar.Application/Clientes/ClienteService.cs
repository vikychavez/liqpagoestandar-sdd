using LiqPagoEstandar.Domain.Entities;
using LiqPagoEstandar.Domain.Exceptions;
using LiqPagoEstandar.Domain.Services;

namespace LiqPagoEstandar.Application.Clientes;

/// <summary>
/// Orquesta el alta, edición y baja de Clientes (RF-004 a RF-010, RF-033). Valida los
/// campos obligatorios y la unicidad de DNI entre Clientes activos antes de tocar el
/// repositorio; nunca infiere un valor faltante (Principio III de la constitución).
/// </summary>
public class ClienteService
{
    private readonly IClienteRepository _repository;

    public ClienteService(IClienteRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Cliente>> GetActivosAsync() => _repository.GetActivosAsync();

    public async Task<Cliente> AltaAsync(ClienteRequest request)
    {
        ValidarCamposObligatorios(request);

        if (await _repository.ExisteDniEntreActivosAsync(request.Dni!))
        {
            throw new ValidationException("El DNI ya existe en otro Cliente activo", nameof(request.Dni));
        }

        var cuit = CuitCalculator.Calculate(request.Dni!, request.Sexo!.Value);
        var cliente = new Cliente(
            request.Dni!,
            cuit,
            request.Sexo!.Value,
            request.Apellido!,
            request.Nombre!,
            request.FechaNacimiento!.Value,
            request.Email!,
            request.Telefono,
            request.Direccion);

        _repository.Add(cliente);
        await _repository.SaveChangesAsync();
        return cliente;
    }

    public async Task<Cliente> EditarAsync(Guid id, ClienteRequest request)
    {
        ValidarCamposObligatorios(request);

        var cliente = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Cliente no encontrado");

        cliente.ActualizarDatos(
            request.Sexo!.Value,
            request.Apellido!,
            request.Nombre!,
            request.FechaNacimiento!.Value,
            request.Email!,
            request.Telefono,
            request.Direccion);

        await _repository.SaveChangesAsync();
        return cliente;
    }

    public async Task BajaAsync(Guid id)
    {
        var cliente = await _repository.FindByIdAsync(id)
            ?? throw new NotFoundException("Cliente no encontrado");

        cliente.DarDeBaja();
        await _repository.SaveChangesAsync();
    }

    private static void ValidarCamposObligatorios(ClienteRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Dni))
        {
            throw new ValidationException("El DNI es obligatorio", nameof(request.Dni));
        }

        if (request.Sexo is null)
        {
            throw new ValidationException("El sexo es obligatorio", nameof(request.Sexo));
        }

        if (string.IsNullOrWhiteSpace(request.Apellido))
        {
            throw new ValidationException("El apellido es obligatorio", nameof(request.Apellido));
        }

        if (string.IsNullOrWhiteSpace(request.Nombre))
        {
            throw new ValidationException("El nombre es obligatorio", nameof(request.Nombre));
        }

        if (request.FechaNacimiento is null)
        {
            throw new ValidationException("La fecha de nacimiento es obligatoria", nameof(request.FechaNacimiento));
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new ValidationException("El correo electrónico es obligatorio", nameof(request.Email));
        }
    }
}
