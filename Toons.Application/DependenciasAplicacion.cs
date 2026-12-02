using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Toons.Application.Autenticacion;
using Toons.Application.Obras;
using Toons.Application.Reportes;

namespace Toons.Application;

public static class DependenciasAplicacion
{
    public static IServiceCollection AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IValidator<LoginSolicitud>, LoginSolicitudValidator>();
        servicios.AddScoped<IValidator<RegistroSolicitud>, RegistroSolicitudValidator>();
        servicios.AddScoped<IAutenticacionService, AutenticacionService>();
        servicios.AddScoped<IRegistroService, RegistroService>();
        servicios.AddScoped<IObrasService, ObrasService>();
        servicios.AddScoped<IReportesService, ReportesService>();
        return servicios;
    }
}
