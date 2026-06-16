using Aplicacion.Abstracciones;

namespace Infraestructura.Reloj;

public class Reloj : IReloj
{
    public DateTime UtcNow => DateTime.Now;
}
