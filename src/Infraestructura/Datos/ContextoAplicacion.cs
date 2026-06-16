using Dominio.Departamentos;
using Dominio.Resenas;
using Dominio.Reservas;
using Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Datos;

public class ContextoAplicacion : DbContext
{
    public ContextoAplicacion(DbContextOptions options)
        : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Departamento> Departamentos => Set<Departamento>();
    public DbSet<Reserva> Reservas => Set<Reserva>();
    public DbSet<Resena> Resenas => Set<Resena>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ContextoAplicacion).Assembly);
    }
}
