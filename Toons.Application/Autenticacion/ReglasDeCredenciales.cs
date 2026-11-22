using FluentValidation;
using Toons.Application.Comun;

namespace Toons.Application.Autenticacion;

internal static class ReglasDeCredenciales
{
    private const int LargoMinimoContrasena = 8;
    private const int LargoMaximoContrasena = 128;
    private const int LargoMaximoCorreo = 254;

    public static IRuleBuilderOptions<T, string> ConCorreoValido<T>(this IRuleBuilderInitial<T, string> regla)
    {
        return regla
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(CodigosError.CorreoObligatorio)
            .MaximumLength(LargoMaximoCorreo).WithErrorCode(CodigosError.CorreoInvalido)
            .EmailAddress().WithErrorCode(CodigosError.CorreoInvalido)
            .Must(TieneDominioValido).WithErrorCode(CodigosError.CorreoInvalido);
    }

    public static IRuleBuilderOptions<T, string> ConContrasenaValida<T>(this IRuleBuilderInitial<T, string> regla)
    {
        return regla
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithErrorCode(CodigosError.ContrasenaObligatoria)
            .MaximumLength(LargoMaximoContrasena).WithErrorCode(CodigosError.ContrasenaCorta)
            .MinimumLength(LargoMinimoContrasena).WithErrorCode(CodigosError.ContrasenaCorta);
    }

    private static bool TieneDominioValido(string? correo)
    {
        if (string.IsNullOrWhiteSpace(correo))
            return false;

        var recortado = correo.Trim();
        if (recortado.Any(char.IsWhiteSpace))
            return false;

        var partes = recortado.Split('@');
        if (partes.Length != 2 || string.IsNullOrEmpty(partes[0]) || string.IsNullOrEmpty(partes[1]))
            return false;

        var dominio = partes[1];
        return dominio.Contains('.') && !dominio.StartsWith('.') && !dominio.EndsWith('.');
    }
}