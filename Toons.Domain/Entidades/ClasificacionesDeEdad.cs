namespace Toons.Domain.Entidades;

public static class ClasificacionesDeEdad
{
    public const string TodoPublico = "todo_publico";
    public const string Mas13 = "+13";
    public const string Mas16 = "+16";
    public const string Mas18 = "+18";

    public static readonly IReadOnlyList<string> Todas = [TodoPublico, Mas13, Mas16, Mas18];
}
