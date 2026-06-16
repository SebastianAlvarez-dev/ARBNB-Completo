using System.Collections.Generic;

namespace Dominio.Departamentos;

public interface IRepositorioDepartamentos
{
    Task<Departamento?> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Departamento>> ObtenerTodosAsync(
        CancellationToken cancellationToken = default
    );
}
