using System.Collections.Generic;
using Aplicacion.DepartamentosFt.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class DepartamentosController(
    IObtenerDepartamentoPorId obtenerDepartamentoPorId,
    IObtenerDepartamentos obtenerDepartamentos
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<DepartamentoDto>>> ObtenerTodos()
    {
        var resultado = await obtenerDepartamentos.EjecutarAsync();
        return resultado.EsFallo ? this.NotFound() : this.Ok(resultado.Valor);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<DepartamentoDto>> ObtenerPorId(Guid id)
    {
        // CAMBIOS: Ya no se hace el llamado desde aquí. Se resuelve el llamado desde Program.cs.
        // await inicializador.InicializarBaseDeDatos();
        var resultado = await obtenerDepartamentoPorId.EjecutarAsync(id);
        return resultado.EsFallo ? this.NotFound() : this.Ok(resultado.Valor);
    }
}
