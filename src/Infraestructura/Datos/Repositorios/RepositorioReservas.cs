using Dominio.Departamentos;
using Dominio.Reservas;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Datos.Repositorios;

public class RepositorioReservas(ContextoAplicacion contexto) : IRepositorioReservas
{
    public void Agregar(Reserva reserva)
    {
        contexto.Reservas.Add(reserva);
        contexto.SaveChanges();
    }

    public async Task<bool> HaySolapamientoAsync(
        Departamento departamento,
        RangoFechas duracion,
        CancellationToken cancellationToken = default
    )
    {
        return await contexto.Reservas.AnyAsync(
            r =>
                r.DepartamentoId == departamento.Id
                && r.Duracion.Inicio < duracion.Fin
                && r.Duracion.Fin > duracion.Inicio,
            cancellationToken
        );
    }

    public async Task<Reserva?> ObtenerPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await contexto.Reservas.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
}

// var reservas = from r in contexto.Reservas
//                 where r.DepartamentoId == departamento.Id &&
//                       r.Duracion.Inicio < duracion.Fin &&
//                       r.Duracion.Fin > duracion.Inicio
//                 select r.Id;
