using Microsoft.EntityFrameworkCore;
using Infraestructura.Datos;
using Microsoft.Extensions.DependencyInjection;
namespace Infraestructura;

public static class InyecionDeDependencia
{
    public static void AgregarInfraestructura(this IServiceCollection servicios)
    {
        servicios.AddDbContext<ContextoAplicacion>(options =>
            options.UseNpgsql("servidorpostgres"));
    }

}
