namespace Dominio.Abstracciones;

public abstract class Entidad
{
    private readonly List<IEventoDominio> eventosDominio = [];

    public Guid Id { get; init; } = Guid.NewGuid();

    public IReadOnlyList<IEventoDominio> ObtenerEventosDominio()
    {
        return this.eventosDominio.ToList();
    }

    public void LimpiarEventosDominio()
    {
        this.eventosDominio.Clear();
    }

    protected void RegistrarEventoDominio(IEventoDominio eventoDominio)
    {
        this.eventosDominio.Add(eventoDominio);
    }
}
