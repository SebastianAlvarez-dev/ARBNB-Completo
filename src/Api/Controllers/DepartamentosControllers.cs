using Aplicacion.DepartamentosFt.Queries;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class DepartamentosController : ControllerBase
{
    [HttpGet("{id}")]
    public async Task<ActionResult<DepartamentoDto>> ObtenerPorId(Guid id)
    {
        var Departamento = DepartamentoDto.Crear(id, "Departamento 1", 1000);
        return Ok(Departamento);
    }

}
