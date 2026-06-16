using Dominio.Abstracciones;
using Dominio.Compartido;
using Dominio.Departamentos;
using Dominio.Reservas.Events;

namespace Dominio.Reservas;

public sealed class Reserva : Entidad
{
    private Reserva(
        Guid departamentoId,
        Guid usuarioId,
        RangoFechas duracion,
        Dinero precioPorPeriodo,
        Dinero tarifaLimpieza,
        Dinero recargoComodidades,
        Dinero precioTotal,
        EstadoReserva estado,
        DateTime creadoEnUtc
    )
    {
        this.DepartamentoId = departamentoId;
        this.UsuarioId = usuarioId;
        this.Duracion = duracion;
        this.PrecioPorPeriodo = precioPorPeriodo;
        this.TarifaLimpieza = tarifaLimpieza;
        this.RecargoComodidades = recargoComodidades;
        this.PrecioTotal = precioTotal;
        this.Estado = estado;
        this.CreadoEnUtc = creadoEnUtc;
    }

    private Reserva() { }

    public Guid DepartamentoId { get; private set; }

    public Guid UsuarioId { get; private set; }

    public RangoFechas Duracion { get; }

    public Dinero PrecioPorPeriodo { get; private set; }

    public Dinero TarifaLimpieza { get; private set; }

    public Dinero RecargoComodidades { get; private set; }

    public Dinero PrecioTotal { get; private set; }

    public EstadoReserva Estado { get; private set; }

    public DateTime CreadoEnUtc { get; private set; }

    public DateTime? ConfirmadoEnUtc { get; private set; }

    public DateTime? RechazadoEnUtc { get; private set; }

    public DateTime? CompletadoEnUtc { get; private set; }

    public DateTime? CanceladoEnUtc { get; private set; }

    public static Reserva Reservar(
        Departamento departamento,
        Guid usuarioId,
        RangoFechas duracion,
        DateTime utcNow
    )
    {
        var detallesPrecio = ServicioPrecios.CalcularPrecio(departamento, duracion);

        var reserva = new Reserva(
            departamento.Id,
            usuarioId,
            duracion,
            detallesPrecio.PrecioPorPeriodo,
            detallesPrecio.TarifaLimpieza,
            detallesPrecio.RecargoComodidades,
            detallesPrecio.PrecioTotal,
            EstadoReserva.Reservada,
            utcNow
        );

        reserva.RegistrarEventoDominio(new ReservaReservadaEventoDominio(reserva.Id));

        departamento.UltimaReservaEnUtc = utcNow;

        return reserva;
    }

    public Resultado Confirmar(DateTime utcNow)
    {
        if (this.Estado != EstadoReserva.Reservada)
            return Resultado.Fallo(ErroresReserva.NoReservado);

        this.Estado = EstadoReserva.Confirmada;
        this.ConfirmadoEnUtc = utcNow;

        this.RegistrarEventoDominio(new ReservaConfirmadaEventoDominio(this.Id));

        return Resultado.Exito();
    }

    public Resultado Rechazar(DateTime utcNow)
    {
        if (this.Estado != EstadoReserva.Reservada)
            return Resultado.Fallo(ErroresReserva.NoReservado);

        this.Estado = EstadoReserva.Rechazada;
        this.RechazadoEnUtc = utcNow;

        this.RegistrarEventoDominio(new ReservaRechazadaEventoDominio(this.Id));

        return Resultado.Exito();
    }

    public Resultado Completar(DateTime utcNow)
    {
        if (this.Estado != EstadoReserva.Confirmada)
            return Resultado.Fallo(ErroresReserva.NoConfirmado);

        this.Estado = EstadoReserva.Completada;
        this.CompletadoEnUtc = utcNow;

        this.RegistrarEventoDominio(new ReservaCompletadaEventoDominio(this.Id));

        return Resultado.Exito();
    }

    public Resultado Cancelar(DateTime utcNow)
    {
        if (this.Estado != EstadoReserva.Confirmada)
            return Resultado.Fallo(ErroresReserva.NoConfirmado);

        var currentDate = DateOnly.FromDateTime(utcNow);

        if (currentDate > this.Duracion.Inicio)
            return Resultado.Fallo(ErroresReserva.YaIniciada);

        this.Estado = EstadoReserva.Cancelada;
        this.CanceladoEnUtc = utcNow;

        this.RegistrarEventoDominio(new ReservaCanceladaEventoDominio(this.Id));

        return Resultado.Exito();
    }
}
