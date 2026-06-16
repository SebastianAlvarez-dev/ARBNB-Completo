using System.Collections.Generic;
using System.Linq;
using Dominio.Abstracciones;
using Dominio.Departamentos;

namespace Aplicacion.DepartamentosFt.Queries;

public interface IObtenerDepartamentos
{
    Task<Resultado<IReadOnlyList<DepartamentoDto>>> EjecutarAsync(
        CancellationToken cancellationToken = default
    );
}

public class ObtenerDepartamentos(IRepositorioDepartamentos repositorioDepartamentos)
    : IObtenerDepartamentos
{
    public async Task<Resultado<IReadOnlyList<DepartamentoDto>>> EjecutarAsync(
        CancellationToken cancellationToken = default
    )
    {
        var departamentos = await repositorioDepartamentos.ObtenerTodosAsync(cancellationToken);
        var dtos = departamentos.Select(DepartamentoDto.Mapear).ToList();
        return Resultado.Exito<IReadOnlyList<DepartamentoDto>>(dtos);
    }
}
