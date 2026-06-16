using Infraestructura.Datos;
using Microsoft.Extensions.DependencyInjection;

public class InicialnicializadorExtensions(ContextoAplicacion contexto)
{
    public async Task InicializarBaseDeDatos()
    {
        await contexto.Database.EnsureDeletedAsync();
        await contexto.Database.EnsureCreatedAsync();
    }
}
