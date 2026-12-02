namespace Toons.Application.Reportes;

public sealed record ReporteActividadUsuariosDto(
    ResumenActividadUsuariosDto Resumen,
    IReadOnlyList<FilaActividadUsuarioDto> Filas);

public sealed record ResumenActividadUsuariosDto(
    int TotalUsuarios,
    int UsuariosConActividad,
    int TotalLecturas);

public sealed record FilaActividadUsuarioDto(
    int UsuarioId,
    string Nombre,
    string Rol,
    int Lecturas,
    int Favoritos,
    int Comentarios,
    int Calificaciones)
{
    public int TotalActividad => Lecturas + Favoritos + Comentarios + Calificaciones;
}
