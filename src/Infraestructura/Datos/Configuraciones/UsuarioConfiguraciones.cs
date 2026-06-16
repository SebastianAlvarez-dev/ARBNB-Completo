using Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Datos.Configuraciones;

public class UsuarioConfiguraciones : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);
        builder
            .Property(u => u.Nombre)
            .HasConversion(n => n.Valor, v => new Nombre(v))
            .IsRequired()
            .HasMaxLength(50);
        builder
            .Property(u => u.Apellido)
            .HasConversion(a => a.Valor, v => new Apellido(v))
            .IsRequired()
            .HasMaxLength(50);
        builder
            .Property(u => u.CorreoElectronico)
            .HasConversion(c => c.Valor, v => new CorreoElectronico(v))
            .IsRequired()
            .HasMaxLength(100);
    }
}
