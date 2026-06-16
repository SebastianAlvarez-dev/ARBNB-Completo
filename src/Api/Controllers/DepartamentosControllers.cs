using Aplicacion.DepartamentosFt.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class DepartamentosController(IObtenerDepartamentoPorId obtenerDepartamentoPorId)
    : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartamentoDto>> ObtenerPorId(Guid id)
    {
        // await inicializador.InicializarBaseDeDatos();
        var Departamento = await obtenerDepartamentoPorId.EjecutarAsync(id);
        return Departamento.EsFallo ? NotFound() : Ok(Departamento.Valor);
    }
}
