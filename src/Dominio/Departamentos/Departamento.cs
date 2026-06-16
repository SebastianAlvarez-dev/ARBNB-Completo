using Dominio.Abstracciones;
using Dominio.Compartido;

namespace Dominio.Departamentos;

public sealed class Departamento : Entidad
{
    public Departamento(
        Nombre nombre,
        Descripcion descripcion,
        Direccion direccion,
        Dinero precio,
        Dinero tarifaLimpieza,
        List<Comodidad> comodidades
    )
    {
        this.Nombre = nombre;
        this.Descripcion = descripcion;
        this.Direccion = direccion;
        this.Precio = precio;
        this.TarifaLimpieza = tarifaLimpieza;
        this.Comodidades = comodidades;
    }

    private Departamento()
    {
    }

    public Nombre Nombre { get; private set; }

    public Descripcion Descripcion { get; private set; }

    public Direccion Direccion { get; private set; }

    public Dinero Precio { get; private set; }

    public Dinero TarifaLimpieza { get; private set; }

    public DateTime? UltimaReservaEnUtc { get; internal set; }

    public List<Comodidad> Comodidades { get; private set; } = new();
}