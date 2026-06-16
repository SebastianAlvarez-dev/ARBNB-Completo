using Aplicacion.Abstracciones;
using Dominio.Departamentos;
using Dominio.Reservas;
using Dominio.Usuarios;
using Infraestructura.Datos;
using Infraestructura.Datos.Repositorios;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infraestructura;

public static class InyecionDeDependencia
{
    public static void AgregarInfraestructura(
        this IServiceCollection servicios,
        IConfiguration configuration
    )
    {
        var cadenaConexion = configuration.GetConnectionString("BDPostgres");
        servicios.AddDbContext<ContextoAplicacion>(options => options.UseNpgsql(cadenaConexion));
        servicios.AddScoped<IRepositorioReservas, RepositorioReservas>();
        servicios.AddScoped<IRepositorioDepartamentos, RepositorioDepartamentos>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddScoped<IReloj, Reloj.Reloj>();
        servicios.AddScoped<InicialnicializadorExtensions>();
    }
}
