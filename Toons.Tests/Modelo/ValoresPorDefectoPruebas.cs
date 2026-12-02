using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Toons.Domain.Entidades;
using Toons.Infrastructure.Persistencia;
using Toons.Tests.Apoyo;
using static Toons.Tests.Apoyo.ConstructorDeDatos;

namespace Toons.Tests.Modelo;

public sealed class ValoresPorDefectoPruebas : IDisposable
{
    private readonly BaseDatosSqlite baseDatos = new();
    private readonly ToonsDbContext contexto;
    private readonly int rolId;
    private readonly int usuarioId;
    private readonly int idiomaId;
    private readonly int obraId;
    private readonly int capituloId;

    public ValoresPorDefectoPruebas()
    {
        contexto = baseDatos.CrearContexto();
        var rol = NuevoRol(contexto);
        var usuario = NuevoUsuario(contexto, rol);
        var idioma = NuevoIdioma(contexto);
        var obra = NuevaObra(contexto, usuario, idioma);
        var capitulo = NuevoCapitulo(contexto, obra);
        rolId = rol.Id;
        usuarioId = usuario.Id;
        idiomaId = idioma.Id;
        obraId = obra.Id;
        capituloId = capitulo.Id;
        contexto.ChangeTracker.Clear();
    }

    private void Ejecutar(string sql)
    {
        using var comando = contexto.Database.GetDbConnection().CreateCommand();
        comando.CommandText = sql;
        comando.ExecuteNonQuery();
    }

    private object[] LeerFila(string sql)
    {
        using var comando = contexto.Database.GetDbConnection().CreateCommand();
        comando.CommandText = sql;
        using var lector = comando.ExecuteReader();
        Assert.True(lector.Read());
        var fila = new object[lector.FieldCount];
        lector.GetValues(fila);
        return fila;
    }

    [Fact]
    public void Un_rol_insertado_sin_las_columnas_nuevas_queda_sin_descripcion_y_sin_permisos()
    {
        Ejecutar("INSERT INTO roles (nombre) VALUES ('moderador')");

        var fila = LeerFila(
            "SELECT descripcion, puede_publicar, puede_moderar, puede_administrar FROM roles WHERE nombre = 'moderador'");

        Assert.Equal([DBNull.Value, 0L, 0L, 0L], fila);
    }

    [Fact]
    public void Un_usuario_insertado_sin_las_columnas_nuevas_queda_activo_sin_avatar_ni_ultimo_acceso()
    {
        Ejecutar($"""
            INSERT INTO usuarios (nombre, correo, contrasena_hash, rol_id, intentos_fallidos, fecha_registro)
            VALUES ('Ana Soto', 'ana@ejemplo.com', 'hash', {rolId}, 0, '2026-01-01 00:00:00')
            """);

        var fila = LeerFila("SELECT avatar_url, activo, ultimo_acceso FROM usuarios WHERE correo = 'ana@ejemplo.com'");

        Assert.Equal([DBNull.Value, 1L, DBNull.Value], fila);
    }

    [Fact]
    public void Un_idioma_insertado_sin_las_columnas_nuevas_queda_activo_y_sin_codigo()
    {
        Ejecutar("INSERT INTO idiomas (nombre) VALUES ('Japonés')");

        var fila = LeerFila("SELECT codigo, activo FROM idiomas WHERE nombre = 'Japonés'");

        Assert.Equal([DBNull.Value, 1L], fila);
    }

    [Fact]
    public void Una_obra_insertada_sin_las_columnas_nuevas_queda_como_webtoon_en_emision_para_todo_publico()
    {
        var antes = DateTime.UtcNow;
        Ejecutar($"""
            INSERT INTO obras (titulo, descripcion, portada, creador_id, idioma_id, fecha_creacion)
            VALUES ('Obra cruda', 'Descripción cruda', 'portada-02.svg', {usuarioId}, {idiomaId}, '2026-01-01 00:00:00')
            """);
        var despues = DateTime.UtcNow;

        var fila = LeerFila(
            "SELECT tipo, estado, clasificacion_edad, fecha_actualizacion FROM obras WHERE titulo = 'Obra cruda'");

        Assert.Equal(["webtoon", "en_emision", "todo_publico"], fila[..3]);
        var fechaActualizacion = DateTime.Parse(
            (string)fila[3], CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal);
        Assert.InRange(fechaActualizacion, antes.AddMinutes(-1), despues.AddMinutes(1));
    }

    [Fact]
    public void Una_lectura_insertada_sin_las_columnas_nuevas_empieza_en_la_pagina_uno_sin_completar()
    {
        Ejecutar($"""
            INSERT INTO lecturas (usuario_id, capitulo_id, fecha_lectura)
            VALUES ({usuarioId}, {capituloId}, '2026-02-01 00:00:00')
            """);

        var fila = LeerFila("SELECT ultima_pagina, completado FROM lecturas");

        Assert.Equal([1L, 0L], fila);
    }

    [Fact]
    public void Un_comentario_insertado_sin_las_columnas_nuevas_queda_visible_y_sin_padre()
    {
        Ejecutar($"""
            INSERT INTO comentarios (usuario_id, obra_id, texto, fecha)
            VALUES ({usuarioId}, {obraId}, 'Qué buen capítulo', '2026-03-01 00:00:00')
            """);

        var fila = LeerFila("SELECT comentario_padre_id, visible FROM comentarios");

        Assert.Equal([DBNull.Value, 1L], fila);
    }

    [Fact]
    public void Una_etiqueta_insertada_sin_las_columnas_nuevas_queda_sin_descripcion()
    {
        Ejecutar("INSERT INTO etiquetas (nombre) VALUES ('Romance')");

        var fila = LeerFila("SELECT descripcion FROM etiquetas WHERE nombre = 'Romance'");

        Assert.Equal([DBNull.Value], fila);
    }

    private T Releer<T>(Func<ToonsDbContext, T> consulta)
    {
        using var lectura = baseDatos.CrearContexto();
        return consulta(lectura);
    }

    [Fact]
    public void Una_obra_creada_con_EF_se_lee_con_los_valores_por_defecto_y_la_fecha_generada_por_la_base()
    {
        var obra = NuevaObra(contexto, contexto.Usuarios.Single(), contexto.Idiomas.Single(), "Obra con EF");

        Assert.NotEqual(default, obra.FechaActualizacion);
        var guardada = Releer(lectura => lectura.Obras.Single(o => o.Id == obra.Id));
        Assert.Equal(("webtoon", "en_emision", "todo_publico"), (guardada.Tipo, guardada.Estado, guardada.ClasificacionEdad));
        Assert.Equal(obra.FechaActualizacion, guardada.FechaActualizacion);
    }

    [Fact]
    public void Un_usuario_desactivado_se_guarda_desactivado()
    {
        contexto.Add(new Usuario
        {
            Nombre = "Persona inactiva",
            Correo = "inactiva@ejemplo.com",
            ContrasenaHash = "hash",
            RolId = rolId,
            FechaRegistro = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
            Activo = false,
        });
        contexto.SaveChanges();

        var guardado = Releer(lectura => lectura.Usuarios.Single(u => u.Correo == "inactiva@ejemplo.com"));

        Assert.False(guardado.Activo);
    }

    [Fact]
    public void Un_idioma_desactivado_se_guarda_desactivado()
    {
        contexto.Add(new Idioma { Nombre = "Latín", Codigo = "la", Activo = false });
        contexto.SaveChanges();

        var guardado = Releer(lectura => lectura.Idiomas.Single(i => i.Codigo == "la"));

        Assert.False(guardado.Activo);
    }

    [Fact]
    public void Un_comentario_oculto_se_guarda_oculto()
    {
        contexto.Add(new Comentario { UsuarioId = usuarioId, ObraId = obraId, Texto = "Contenido ocultado", Visible = false });
        contexto.SaveChanges();

        var guardado = Releer(lectura => lectura.Comentarios.Single());

        Assert.False(guardado.Visible);
    }

    [Fact]
    public void Una_lectura_con_pagina_y_completado_explicitos_los_conserva()
    {
        contexto.Add(new Lectura
        {
            UsuarioId = usuarioId,
            CapituloId = capituloId,
            FechaLectura = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc),
            UltimaPagina = 12,
            Completado = true,
        });
        contexto.SaveChanges();

        var guardada = Releer(lectura => lectura.Lecturas.Single());

        Assert.Equal((12, true), (guardada.UltimaPagina, guardada.Completado));
    }

    public void Dispose()
    {
        contexto.Dispose();
        baseDatos.Dispose();
    }
}
