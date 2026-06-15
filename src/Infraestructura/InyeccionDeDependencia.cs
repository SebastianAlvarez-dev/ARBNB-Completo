using Microsoft.EntityFrameworkCore;
using Infraestructura.Datos;
using Dominio.Reservas;
using Dominio.Departamentos;
using Dominio.Usuarios;
using Infraestructura.Datos.Repositorios;
using Microsoft.Extensions.DependencyInjection;
using Aplicacion.Abstracciones;
using Microsoft.Extensions.Configuration;
namespace Infraestructura;

public static class InyecionDeDependencia
{
    public static void AgregarInfraestructura(this IServiceCollection servicios,IConfiguration configuration)
    {
        var cadenaConexion = configuration.GetConnectionString("BDPostgres");
        servicios.AddDbContext<ContextoAplicacion>(options =>
            options.UseNpgsql(cadenaConexion));
        servicios.AddScoped<IRepositorioReservas, RepositorioReservas>();
        servicios.AddScoped<IRepositorioDepartamentos, RepositorioDepartamentos>();
        servicios.AddScoped<IRepositorioUsuarios, RepositorioUsuarios>();
        servicios.AddScoped<IReloj, Reloj.Reloj>();
    }

}
