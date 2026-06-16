using Dominio.Usuarios;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Datos.Repositorios;

public class RepositorioUsuarios(ContextoAplicacion contexto) : IRepositorioUsuarios
{
    public void Agregar(Usuario usuario)
    {
        contexto.Usuarios.Add(usuario);
        contexto.SaveChanges();
    }

    public async Task<Usuario?> ObtenerPorIdAsync(
        Guid id,
        CancellationToken cancellationToken = default
    )
    {
        return await contexto.Usuarios.FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }
}
