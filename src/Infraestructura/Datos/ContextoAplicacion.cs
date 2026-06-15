using Microsoft.EntityFrameworkCore;
using Dominio.Reservas;  
using Dominio.Usuarios;
using Dominio.Departamentos;
using Dominio.Resenas;
namespace Infraestructura.Datos;
public class ContextoAplicacion(DbContextOptions<ContextoAplicacion> options) : DbContext(options)
{
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Resena> Resenas => Set<Resena>();
    
}
