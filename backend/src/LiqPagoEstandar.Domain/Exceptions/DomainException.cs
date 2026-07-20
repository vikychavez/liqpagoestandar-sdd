namespace LiqPagoEstandar.Domain.Exceptions;

public abstract class DomainException : Exception
{
    protected DomainException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Dato obligatorio faltante o inválido en un alta/edición (400). El campo se expone
/// para que el cliente pueda resaltarlo, según contracts/api-contracts.md.
/// </summary>
public class ValidationException : DomainException
{
    public string? Campo { get; }

    public ValidationException(string message, string? campo = null)
        : base(message)
    {
        Campo = campo;
    }
}

/// <summary>
/// La entidad solicitada no existe (404).
/// </summary>
public class NotFoundException : DomainException
{
    public NotFoundException(string message)
        : base(message)
    {
    }
}

/// <summary>
/// Cuenta bloqueada temporalmente tras intentos fallidos de login (423, FR-002a).
/// </summary>
public class AccountLockedException : DomainException
{
    public DateTimeOffset BloqueadoHasta { get; }

    public AccountLockedException(string message, DateTimeOffset bloqueadoHasta)
        : base(message)
    {
        BloqueadoHasta = bloqueadoHasta;
    }
}
