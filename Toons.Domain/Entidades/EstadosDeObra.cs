namespace Toons.Domain.Entidades;

public static class EstadosDeObra
{
    public const string EnEmision = "en_emision";
    public const string Finalizada = "finalizada";
    public const string Pausada = "pausada";
    public const string Cancelada = "cancelada";

    public static readonly IReadOnlyList<string> Todos = [EnEmision, Finalizada, Pausada, Cancelada];
}
