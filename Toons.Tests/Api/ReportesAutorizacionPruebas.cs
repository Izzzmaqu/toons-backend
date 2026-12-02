using System.Collections.Concurrent;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.AspNetCore.DataProtection.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Toons.Api.Controllers;
using Toons.Application.Autenticacion;
using Toons.Application.Reportes;
using Toons.Domain.Entidades;

namespace Toons.Tests.Api;

public sealed class ReportesAutorizacionPruebas(WebApplicationFactory<ReportesController> fabrica)
    : IClassFixture<WebApplicationFactory<ReportesController>>
{
    private const string Popularidad = "/api/reportes/popularidad-obras";
    private const string Actividad = "/api/reportes/actividad-usuarios";

    [Theory]
    [InlineData(Popularidad, false)]
    [InlineData(Popularidad, true)]
    [InlineData(Actividad, false)]
    [InlineData(Actividad, true)]
    public async Task Token_ausente_o_invalido_devuelve_401(string ruta, bool enviarTokenInvalido)
    {
        using var aplicacion = AplicacionDePrueba();
        using var cliente = aplicacion.CreateClient();
        if (enviarTokenInvalido)
        {
            cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "token-invalido");
        }

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Theory]
    [InlineData(Popularidad)]
    [InlineData(Actividad)]
    public async Task Token_valido_de_lector_devuelve_403(string ruta)
    {
        using var aplicacion = AplicacionDePrueba();
        using var cliente = CrearClienteConRol(aplicacion, NombresDeRol.Lector);

        using var respuesta = await cliente.GetAsync(ruta);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Fact]
    public async Task Administrador_obtiene_el_contrato_de_popularidad_con_promedio_nulo_y_no_store()
    {
        using var aplicacion = AplicacionDePrueba();
        using var cliente = CrearClienteConRol(aplicacion, NombresDeRol.Administrador);
        using var respuesta = await cliente.GetAsync(Popularidad);

        await AfirmarContratoAsync(respuesta, """
            {
              "resumen": { "totalObras": 2, "totalLecturas": 3, "totalFavoritos": 2 },
              "filas": [
                {
                  "obraId": 1, "titulo": "Obra de prueba", "capitulos": 2, "lecturas": 3,
                  "favoritos": 2, "promedioCalificacion": 4.5, "comentarios": 2
                },
                {
                  "obraId": 2, "titulo": "Sin actividad", "capitulos": 0, "lecturas": 0,
                  "favoritos": 0, "promedioCalificacion": null, "comentarios": 0
                }
              ]
            }
            """);
    }

    [Fact]
    public async Task Administrador_obtiene_el_contrato_de_actividad_sin_datos_privados_y_con_no_store()
    {
        using var aplicacion = AplicacionDePrueba();
        using var cliente = CrearClienteConRol(aplicacion, NombresDeRol.Administrador);
        using var respuesta = await cliente.GetAsync(Actividad);

        await AfirmarContratoAsync(respuesta, """
            {
              "resumen": { "totalUsuarios": 1, "usuariosConActividad": 1, "totalLecturas": 3 },
              "filas": [
                {
                  "usuarioId": 7, "nombre": "Persona de prueba", "rol": "lector", "lecturas": 3,
                  "favoritos": 2, "comentarios": 1, "calificaciones": 1, "totalActividad": 7
                }
              ]
            }
            """);
    }

    private WebApplicationFactory<ReportesController> AplicacionDePrueba()
    {
        return fabrica.WithWebHostBuilder(builder =>
        {
            // El host de pruebas no ejecuta migraciones de Development ni necesita abrir una conexión.
            builder.UseEnvironment("Testing");
            builder.UseSetting("ConnectionStrings:Toons", "Host=127.0.0.1;Database=toons_pruebas");
            builder.UseSetting("Jwt:Clave", Convert.ToHexString(RandomNumberGenerator.GetBytes(32)));
            builder.ConfigureTestServices(servicios =>
            {
                servicios.Configure<KeyManagementOptions>(opciones =>
                    opciones.XmlRepository = new RepositorioDeClavesEnMemoria());
                servicios.RemoveAll<IReportesService>();
                servicios.AddSingleton<IReportesService, ReportesFijos>();
            });
        });
    }

    private static HttpClient CrearClienteConRol(WebApplicationFactory<ReportesController> aplicacion, string rol)
    {
        var cliente = aplicacion.CreateClient();
        var generador = aplicacion.Services.GetRequiredService<IGeneradorToken>();
        var usuario = new Usuario
        {
            Id = 1,
            Nombre = "Persona de prueba",
            Correo = "persona@ejemplo.com",
            ContrasenaHash = "hash-de-prueba",
            Rol = new Rol { Nombre = rol },
        };
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", generador.Generar(usuario));

        return cliente;
    }

    private static async Task AfirmarContratoAsync(HttpResponseMessage respuesta, string contrato)
    {
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.True(respuesta.Headers.CacheControl?.NoStore);
        Assert.Equal("application/json", respuesta.Content.Headers.ContentType?.MediaType);

        using var esperado = JsonDocument.Parse(contrato);
        using var obtenido = JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync());
        Assert.True(
            JsonElement.DeepEquals(esperado.RootElement, obtenido.RootElement),
            $"El contrato JSON recibido fue: {obtenido.RootElement}");
    }

    private sealed class RepositorioDeClavesEnMemoria : IXmlRepository
    {
        private readonly ConcurrentQueue<XElement> elementos = new();

        public IReadOnlyCollection<XElement> GetAllElements() => elementos.ToArray();

        public void StoreElement(XElement element, string friendlyName) => elementos.Enqueue(new XElement(element));
    }

    private sealed class ReportesFijos : IReportesService
    {
        public Task<ReportePopularidadObrasDto> ObtenerPopularidadObrasAsync(CancellationToken cancelacion)
        {
            return Task.FromResult(new ReportePopularidadObrasDto(
                new ResumenPopularidadObrasDto(2, 3, 2),
                [
                    new FilaPopularidadObraDto(1, "Obra de prueba", 2, 3, 2, 4.5, 2),
                    new FilaPopularidadObraDto(2, "Sin actividad", 0, 0, 0, null, 0),
                ]));
        }

        public Task<ReporteActividadUsuariosDto> ObtenerActividadUsuariosAsync(CancellationToken cancelacion)
        {
            return Task.FromResult(new ReporteActividadUsuariosDto(
                new ResumenActividadUsuariosDto(1, 1, 3),
                [new FilaActividadUsuarioDto(7, "Persona de prueba", NombresDeRol.Lector, 3, 2, 1, 1)]));
        }
    }
}
