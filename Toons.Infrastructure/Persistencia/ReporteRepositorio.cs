using Microsoft.EntityFrameworkCore;
using Toons.Application.Reportes;

namespace Toons.Infrastructure.Persistencia;

public sealed class ReporteRepositorio(ToonsDbContext contexto) : IReporteRepositorio
{
    public async Task<IReadOnlyList<FilaPopularidadObraDto>> ObtenerPopularidadObrasAsync(CancellationToken cancelacion)
    {
        // Cada agregado se calcula por separado para que las colecciones no multipliquen sus filas entre sí.
        return await contexto.Obras
            .AsNoTracking()
            .Select(obra => new FilaPopularidadObraDto(
                obra.Id,
                obra.Titulo,
                obra.Capitulos.Count(),
                contexto.Lecturas.Count(lectura => lectura.Capitulo.ObraId == obra.Id),
                obra.Favoritos.Count(),
                obra.Calificaciones.Average(calificacion => (double?)calificacion.Puntaje),
                obra.Comentarios.Count()))
            .ToListAsync(cancelacion);
    }

    public async Task<IReadOnlyList<FilaActividadUsuarioDto>> ObtenerActividadUsuariosAsync(CancellationToken cancelacion)
    {
        return await contexto.Usuarios
            .AsNoTracking()
            .Select(usuario => new FilaActividadUsuarioDto(
                usuario.Id,
                usuario.Nombre,
                usuario.Rol.Nombre,
                usuario.Lecturas.Count(),
                usuario.Favoritos.Count(),
                usuario.Comentarios.Count(),
                usuario.Calificaciones.Count()))
            .ToListAsync(cancelacion);
    }
}
