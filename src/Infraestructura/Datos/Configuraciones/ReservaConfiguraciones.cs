using Dominio.Compartido;
using Dominio.Reservas;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infraestructura.Datos.Configuraciones;

public class ReservaConfiguraciones : IEntityTypeConfiguration<Reserva>
{
    public void Configure(EntityTypeBuilder<Reserva> builder)
    {
        builder.ToTable("Reservas");
        builder.HasKey(r => r.Id);
        builder.Property(r => r.UsuarioId).IsRequired();
        builder.Property(r => r.DepartamentoId).IsRequired();
        builder.OwnsOne(
            r => r.Duracion,
            f =>
            {
                f.Property(d => d.Inicio).HasColumnName("FechaInicio").IsRequired();
                f.Property(d => d.Fin).HasColumnName("FechaFin").IsRequired();
            }
        );
        builder.OwnsOne(
            r => r.PrecioTotal,
            p =>
            {
                p.Property(d => d.Monto).HasColumnName("PrecioTotalMonto").IsRequired();
                p.Property(d => d.Moneda)
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("PrecioTotalMoneda")
                    .IsRequired();
            }
        );
        builder.OwnsOne(
            r => r.TarifaLimpieza,
            t =>
            {
                t.Property(d => d.Monto).HasColumnName("TarifaLimpiezaMonto").IsRequired();
                t.Property(d => d.Moneda)
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("TarifaLimpiezaMoneda")
                    .IsRequired();
            }
        );
        builder.OwnsOne(
            r => r.RecargoComodidades,
            c =>
            {
                c.Property(d => d.Monto).HasColumnName("RecargoComodidadesMonto").IsRequired();
                c.Property(d => d.Moneda)
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("RecargoComodidadesMoneda")
                    .IsRequired();
            }
        );
        builder.OwnsOne(
            r => r.PrecioPorPeriodo,
            p =>
            {
                p.Property(d => d.Monto).HasColumnName("PrecioPorPeriodoMonto").IsRequired();
                p.Property(d => d.Moneda)
                    .HasConversion(m => m.Codigo, v => Moneda.DesdeCodigo(v))
                    .HasColumnName("PrecioPorPeriodoMoneda")
                    .IsRequired();
            }
        );
        builder
            .Property(r => r.Estado)
            .HasConversion(e => e.Valor, e => EstadoReserva.DesdeValor(e))
            .IsRequired();
        builder.Property(r => r.CreadoEnUtc).IsRequired();
        builder.Property(r => r.ConfirmadoEnUtc).IsRequired(false);
        builder.Property(r => r.RechazadoEnUtc).IsRequired(false);
        builder.Property(r => r.CompletadoEnUtc).IsRequired(false);
        builder.Property(r => r.CanceladoEnUtc).IsRequired(false);
    }
}
