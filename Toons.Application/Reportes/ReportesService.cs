namespace Toons.Application.Reportes;

public sealed class ReportesService(IReporteRepositorio reportes) : IReportesService
{
    public async Task<ReportePopularidadObrasDto> ObtenerPopularidadObrasAsync(CancellationToken cancelacion)
    {
        var obras = await reportes.ObtenerPopularidadObrasAsync(cancelacion);
        var filas = obras.OrderByDescending(obra => obra.Lecturas)
            .ThenBy(obra => obra.ObraId)
            .ToArray();

        var resumen = new ResumenPopularidadObrasDto(
            filas.Length,
            filas.Sum(obra => obra.Lecturas),
            filas.Sum(obra => obra.Favoritos));

        return new ReportePopularidadObrasDto(resumen, filas);
    }

    public async Task<ReporteActividadUsuariosDto> ObtenerActividadUsuariosAsync(CancellationToken cancelacion)
    {
        var usuarios = await reportes.ObtenerActividadUsuariosAsync(cancelacion);
        var filas = usuarios.OrderByDescending(usuario => usuario.TotalActividad)
            .ThenBy(usuario => usuario.UsuarioId)
            .ToArray();

        var resumen = new ResumenActividadUsuariosDto(
            filas.Length,
            filas.Count(usuario => usuario.TotalActividad > 0),
            filas.Sum(usuario => usuario.Lecturas));

        return new ReporteActividadUsuariosDto(resumen, filas);
    }
}
