using System.Text.RegularExpressions;

namespace ProjetoFinalDev1.Domain.Services;

public static partial class NormalizadoService
{
    public static bool TextoVazioOuNulo(string? texto) => string.IsNullOrWhiteSpace(texto);

    public static string LimparEspacos(string? texto) =>
        string.IsNullOrWhiteSpace(texto) ? string.Empty : EspacosRegex().Replace(texto, " ").Trim();

    public static string ParaMaiusculo(string? texto) =>
        string.IsNullOrEmpty(texto) ? string.Empty : texto.ToUpperInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspacosRegex();
}