using Dominio.Compartido;
using Dominio.Departamentos;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Datos.Configuraciones;

public class DepartamentoConfiguration : IEntityTypeConfiguration<Departamento>
{
    public void Configure(EntityTypeBuilder<Departamento> builder)
    {
        builder.ToTable("Departamentos");
        builder.HasKey(d => d.Id);
        builder
            .Property(d => d.Nombre)
            .HasConversion(n => n.Valor, v => new Nombre(v))
            .IsRequired()
            .HasMaxLength(100);
        builder
            .Property(d => d.Descripcion)
            .HasConversion(d => d.Valor, v => new Descripcion(v))
            .IsRequired()
            .HasMaxLength(500);
        builder
            .Property(d => d.Direccion)
            .HasConversion(d => d.Valor, v => Direccion.FromValor(v))
            .IsRequired()
            .HasMaxLength(200);
        builder.OwnsOne(
            d => d.Precio,
            p =>
            {
                p.Property(d => d.Monto).HasColumnName("PrecioMonto").IsRequired();
                p.Property(d =>
                        d.Moneda) // CAMBIOS: Se agrega la conversión para el tipo Moneda, almacenando su código en la base de datos y recuperándolo al leer los datos.
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("PrecioMoneda")
                    .IsRequired();
            }
        );
        builder.OwnsOne(
            d => d.TarifaLimpieza,
            t =>
            {
                t.Property(d => d.Monto).HasColumnName("TarifaLimpiezaMonto").IsRequired();
                t.Property(d => d.Moneda)
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("TarifaLimpiezaMoneda")
                    .IsRequired();
            }
        );
        builder.Property(d => d.UltimaReservaEnUtc).IsRequired(false);
        builder
            .Property(d => d.Comodidades)
            .HasConversion(
                c => string.Join(",", c.Select(co => co.Valor)),
                v =>
                    v.Split(",", StringSplitOptions.RemoveEmptyEntries)
                        .Select(val => Comodidad.DesdeValor(int.Parse(val)))
                        .ToList()
            )
            .IsRequired();
    }
}