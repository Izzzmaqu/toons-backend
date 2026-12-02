namespace Toons.Application.Reportes;

public interface IReporteRepositorio
{
    Task<IReadOnlyList<FilaPopularidadObraDto>> ObtenerPopularidadObrasAsync(CancellationToken cancelacion);
    Task<IReadOnlyList<FilaActividadUsuarioDto>> ObtenerActividadUsuariosAsync(CancellationToken cancelacion);
}
