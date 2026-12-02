namespace Toons.Application.Reportes;

public interface IReportesService
{
    Task<ReportePopularidadObrasDto> ObtenerPopularidadObrasAsync(CancellationToken cancelacion);
    Task<ReporteActividadUsuariosDto> ObtenerActividadUsuariosAsync(CancellationToken cancelacion);
}
