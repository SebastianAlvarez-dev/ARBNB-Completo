using Aplicacion.DepartamentosFt.Queries;
using Aplicacion.ReservasFt.Comandos;
using Microsoft.Extensions.DependencyInjection;

namespace Aplicacion;

public static class InyecionDeDependencia
{
    public static void AgregarAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<IReservar, Reservar>();
        servicios.AddScoped<IObtenerDepartamentoPorId, ObtenerDepartamentoPorId>();
        servicios.AddScoped<IObtenerDepartamentos, ObtenerDepartamentos>();
    }
}
