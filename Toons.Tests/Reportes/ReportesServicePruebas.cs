using System.Data.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Toons.Application.Reportes;
using Toons.Domain.Entidades;
using Toons.Infrastructure.Persistencia;
using Toons.Tests.Apoyo;
using static Toons.Tests.Apoyo.ConstructorDeDatos;

namespace Toons.Tests.Reportes;

public sealed class ReportesServicePruebas
{
    private static readonly DateTime FechaRegistro = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task Popularidad_cuenta_filas_independientes_con_repeticiones_y_ordena_empates_por_id()
    {
        using var baseDatos = new BaseDatosSqlite();
        await using var contexto = baseDatos.CrearContexto();
        var rol = NuevoRol(contexto);
        var primeraPersona = NuevoUsuario(contexto, rol, "primera@ejemplo.com");
        var segundaPersona = NuevoUsuario(contexto, rol, "segunda@ejemplo.com");
        var terceraPersona = NuevoUsuario(contexto, rol, "tercera@ejemplo.com");
        var idioma = NuevoIdioma(contexto);
        var sinActividad = NuevaObra(contexto, primeraPersona, idioma, "Sin actividad");
        var empatePrimero = NuevaObra(contexto, primeraPersona, idioma, "Lectura empatada");
        var principal = NuevaObra(contexto, primeraPersona, idioma, "Obra principal");
        var empateUltimo = NuevaObra(contexto, primeraPersona, idioma, "Lectura empatada");
        var capituloUno = NuevoCapitulo(contexto, principal);
        var capituloDos = NuevoCapitulo(contexto, principal, numero: 2);

        NuevaLectura(contexto, primeraPersona, capituloUno, FechaRegistro);
        NuevaLectura(contexto, primeraPersona, capituloUno, FechaRegistro);
        NuevaLectura(contexto, segundaPersona, capituloDos, FechaRegistro);
        NuevaLectura(contexto, primeraPersona, NuevoCapitulo(contexto, empatePrimero), FechaRegistro);
        NuevaLectura(contexto, segundaPersona, NuevoCapitulo(contexto, empateUltimo), FechaRegistro);
        contexto.AddRange(
            CrearFavorito(primeraPersona, principal),
            CrearFavorito(segundaPersona, principal),
            CrearComentario(primeraPersona, principal, "Primer comentario"),
            CrearComentario(primeraPersona, principal, "Segundo comentario"),
            CrearCalificacion(primeraPersona, principal, 5),
            CrearCalificacion(segundaPersona, principal, 5),
            CrearCalificacion(terceraPersona, principal, 2));
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        var resultado = await new ReportesService(new ReporteRepositorio(contexto))
            .ObtenerPopularidadObrasAsync(CancellationToken.None);

        Assert.Equal(
            [
                new FilaPopularidadObraDto(principal.Id, principal.Titulo, 2, 3, 2, 4, 2),
                new FilaPopularidadObraDto(empatePrimero.Id, empatePrimero.Titulo, 1, 1, 0, null, 0),
                new FilaPopularidadObraDto(empateUltimo.Id, empateUltimo.Titulo, 1, 1, 0, null, 0),
                new FilaPopularidadObraDto(sinActividad.Id, sinActividad.Titulo, 0, 0, 0, null, 0),
            ],
            resultado.Filas);
        Assert.Equal(new ResumenPopularidadObrasDto(4, 5, 2), resultado.Resumen);
        Assert.Empty(contexto.ChangeTracker.Entries());
    }

    [Fact]
    public async Task Actividad_cuenta_por_usuario_y_rol_incluye_ceros_y_ordena_empates_por_id()
    {
        using var baseDatos = new BaseDatosSqlite();
        await using var contexto = baseDatos.CrearContexto();
        var lector = NuevoRol(contexto, NombresDeRol.Lector);
        var administrador = NuevoRol(contexto, NombresDeRol.Administrador);
        var sinActividad = NuevoUsuario(contexto, lector, "sin-actividad@ejemplo.com");
        var empatePrimero = NuevoUsuario(contexto, lector, "primer-empate@ejemplo.com");
        var activo = NuevoUsuario(contexto, administrador, "activo@ejemplo.com");
        var empateUltimo = NuevoUsuario(contexto, lector, "ultimo-empate@ejemplo.com");
        var idioma = NuevoIdioma(contexto);
        var primeraObra = NuevaObra(contexto, sinActividad, idioma);
        var segundaObra = NuevaObra(contexto, sinActividad, idioma);
        var primerCapitulo = NuevoCapitulo(contexto, primeraObra);
        var segundoCapitulo = NuevoCapitulo(contexto, segundaObra);

        NuevaLectura(contexto, activo, primerCapitulo, FechaRegistro);
        NuevaLectura(contexto, activo, primerCapitulo, FechaRegistro);
        NuevaLectura(contexto, activo, segundoCapitulo, FechaRegistro);
        NuevaLectura(contexto, empateUltimo, segundoCapitulo, FechaRegistro);
        contexto.AddRange(
            CrearFavorito(activo, primeraObra),
            CrearFavorito(activo, segundaObra),
            CrearFavorito(empatePrimero, primeraObra),
            CrearComentario(activo, primeraObra, "Primer comentario"),
            CrearComentario(activo, primeraObra, "Segundo comentario"),
            CrearCalificacion(activo, primeraObra, 4),
            CrearCalificacion(activo, segundaObra, 4));
        await contexto.SaveChangesAsync();
        contexto.ChangeTracker.Clear();

        var resultado = await new ReportesService(new ReporteRepositorio(contexto))
            .ObtenerActividadUsuariosAsync(CancellationToken.None);

        Assert.Equal(
            [
                new FilaActividadUsuarioDto(activo.Id, activo.Nombre, administrador.Nombre, 3, 2, 2, 2),
                new FilaActividadUsuarioDto(empatePrimero.Id, empatePrimero.Nombre, lector.Nombre, 0, 1, 0, 0),
                new FilaActividadUsuarioDto(empateUltimo.Id, empateUltimo.Nombre, lector.Nombre, 1, 0, 0, 0),
                new FilaActividadUsuarioDto(sinActividad.Id, sinActividad.Nombre, lector.Nombre, 0, 0, 0, 0),
            ],
            resultado.Filas);
        Assert.Equal([9, 1, 1, 0], resultado.Filas.Select(fila => fila.TotalActividad));
        Assert.Equal(new ResumenActividadUsuariosDto(4, 3, 4), resultado.Resumen);
        Assert.Empty(contexto.ChangeTracker.Entries());
    }

    [Fact]
    public async Task Base_vacia_devuelve_filas_vacias_e_indicadores_en_cero_en_ambos_reportes()
    {
        using var baseDatos = new BaseDatosSqlite();
        await using var contexto = baseDatos.CrearContexto();
        var reportes = new ReportesService(new ReporteRepositorio(contexto));

        var obras = await reportes.ObtenerPopularidadObrasAsync(CancellationToken.None);
        var usuarios = await reportes.ObtenerActividadUsuariosAsync(CancellationToken.None);

        Assert.Empty(obras.Filas);
        Assert.Equal(new ResumenPopularidadObrasDto(0, 0, 0), obras.Resumen);
        Assert.Empty(usuarios.Filas);
        Assert.Equal(new ResumenActividadUsuariosDto(0, 0, 0), usuarios.Resumen);
    }

    [Fact]
    public async Task Npgsql_traduce_las_proyecciones_de_ambos_reportes_antes_de_conectarse()
    {
        var opciones = new DbContextOptionsBuilder<ToonsDbContext>()
            .UseNpgsql("Host=127.0.0.1;Port=1;Database=toons_pruebas;Timeout=1")
            .UseSnakeCaseNamingConvention()
            .AddInterceptors(new ConexionSinRed(), new CapturadorDeConsulta())
            .Options;
        await using var contexto = new ToonsDbContext(opciones);
        var repositorio = new ReporteRepositorio(contexto);

        var obras = await Assert.ThrowsAsync<ConsultaCapturada>(() =>
            repositorio.ObtenerPopularidadObrasAsync(CancellationToken.None));
        var usuarios = await Assert.ThrowsAsync<ConsultaCapturada>(() =>
            repositorio.ObtenerActividadUsuariosAsync(CancellationToken.None));

        Assert.Contains("lecturas", obras.Sql);
        Assert.Contains("avg(", obras.Sql, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("roles", usuarios.Sql);
        Assert.Contains("calificaciones", usuarios.Sql);
    }

    private static Favorito CrearFavorito(Usuario usuario, Obra obra) => new()
    {
        UsuarioId = usuario.Id,
        ObraId = obra.Id,
        FechaMarcado = FechaRegistro,
    };

    private static Comentario CrearComentario(Usuario usuario, Obra obra, string texto) => new()
    {
        UsuarioId = usuario.Id,
        ObraId = obra.Id,
        Texto = texto,
        Fecha = FechaRegistro,
    };

    private static Calificacion CrearCalificacion(Usuario usuario, Obra obra, int puntaje) => new()
    {
        UsuarioId = usuario.Id,
        ObraId = obra.Id,
        Puntaje = puntaje,
        Fecha = FechaRegistro,
    };

    private sealed class ConexionSinRed : DbConnectionInterceptor
    {
        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection,
            ConnectionEventData eventData,
            InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            // Npgsql abre la conexión antes de preparar el comando. La prueba omite esa apertura.
            return ValueTask.FromResult(InterceptionResult.Suppress());
        }
    }

    private sealed class CapturadorDeConsulta : DbCommandInterceptor
    {
        public override DbCommand CommandInitialized(CommandEndEventData eventData, DbCommand result)
        {
            // Captura el SQL real de Npgsql antes de ejecutar el comando.
            var sql = result.CommandText;
            result.Dispose();
            throw new ConsultaCapturada(sql);
        }
    }

    private sealed class ConsultaCapturada(string sql) : Exception
    {
        public string Sql { get; } = sql;
    }
}
