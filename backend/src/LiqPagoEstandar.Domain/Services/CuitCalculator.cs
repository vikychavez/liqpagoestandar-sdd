using LiqPagoEstandar.Domain.Enums;

namespace LiqPagoEstandar.Domain.Services;

/// <summary>
/// Calcula el CUIT a partir del DNI y el sexo de un Cliente (RF-006, RF-033),
/// usando el algoritmo estándar vigente en Argentina: prefijo por sexo + dígito
/// verificador módulo 11, con las dos excepciones estándar del algoritmo (ver
/// Assumptions del spec).
/// </summary>
public static class CuitCalculator
{
    private static readonly int[] Multiplicadores = { 5, 4, 3, 2, 7, 6, 5, 4, 3, 2 };

    public static string Calculate(string dni, Sexo sexo)
    {
        var dniDigits = dni.Trim().PadLeft(8, '0');
        if (dniDigits.Length != 8 || !dniDigits.All(char.IsDigit))
        {
            throw new ArgumentException("El DNI debe tener hasta 8 dígitos numéricos", nameof(dni));
        }

        var prefijo = sexo == Sexo.Femenino ? "27" : "20";
        var digitos = (prefijo + dniDigits).Select(c => c - '0').ToArray();

        var suma = 0;
        for (var i = 0; i < digitos.Length; i++)
        {
            suma += digitos[i] * Multiplicadores[i];
        }

        var resto = suma % 11;
        var verificador = 11 - resto;

        if (verificador == 11)
        {
            verificador = 0;
        }
        else if (verificador == 10)
        {
            // Excepción estándar del algoritmo: cuando el verificador da 10, se usa
            // el prefijo 23 (válido para ambos sexos) y verificador 9.
            prefijo = "23";
            verificador = 9;
        }

        return $"{prefijo}-{dniDigits}-{verificador}";
    }
}
