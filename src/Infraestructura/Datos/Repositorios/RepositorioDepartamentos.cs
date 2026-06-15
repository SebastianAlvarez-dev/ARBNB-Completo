using Dominio.Departamentos;
using Microsoft.EntityFrameworkCore;
namespace Infraestructura.Datos.Repositorios;

public class RepositorioDepartamentos(ContextoAplicacion contexto) : IRepositorioDepartamentos
{
    public async Task<Departamento?> ObtenerPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default) =>
        await contexto.Departamentos.FirstOrDefaultAsync(d => d.Id == id, cancellationToken);
        
}

    // await _contexto.Departamentos.SingleAsync(d => d.Id == id, cancellationToken);
    // await _contexto.Departamentos.Where(d => d.Id == id).SingleOrDefaultAsync(cancellationToken);
    // return await _contexto.Departamentos.FindAsync(new object[] { id }, cancellationToken);