namespace Infraestructura.Datos.Configuraciones;

using Dominio.Resenas;
using Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ResenaConfiguraciones : IEntityTypeConfiguration<Resena>
{
    public void Configure(EntityTypeBuilder<Resena> builder)
    {
        builder.ToTable("Resenas");
        builder.HasKey(r => r.Id);
        builder
            .Property(r => r.Comentario)
            .HasConversion(c => c.Valor, v => new Comentario(v))
            .IsRequired()
            .HasMaxLength(500);
        builder
            .Property(r => r.Calificacion)
            .HasConversion(c => c.Valor, v => Calificacion.Crear(v).Valor)
            .IsRequired();
        builder.Property(r => r.UsuarioId).IsRequired();
        builder.Property(r => r.DepartamentoId).IsRequired();
    }
}
