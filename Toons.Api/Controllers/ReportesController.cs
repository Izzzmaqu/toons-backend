using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Toons.Application.Reportes;
using Toons.Domain.Entidades;

namespace Toons.Api.Controllers;

[ApiController]
// El rol del JWT validado protege ambos reportes incluso al acceder directamente a la API.
[Authorize(Roles = NombresDeRol.Administrador)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/reportes")]
public sealed class ReportesController(IReportesService reportes) : ControllerBase
{
    [HttpGet("popularidad-obras")]
    public Task<ReportePopularidadObrasDto> ObtenerPopularidadObras(CancellationToken cancelacion)
    {
        return reportes.ObtenerPopularidadObrasAsync(cancelacion);
    }

    [HttpGet("actividad-usuarios")]
    public Task<ReporteActividadUsuariosDto> ObtenerActividadUsuarios(CancellationToken cancelacion)
    {
        return reportes.ObtenerActividadUsuariosAsync(cancelacion);
    }
}
