using Microsoft.EntityFrameworkCore;
using Dominio.Usuarios;
namespace Infraestructura.Datos;
public class ContextoAplicacion : DbContext
{
    public ContextoAplicacion(DbContextOptions<ContextoAplicacion> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
}