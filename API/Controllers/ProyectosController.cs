using BackEnd;
using Microsoft.AspNetCore.Mvc;

namespace TDD_bpg_eca.API.Controllers;

[ApiController]
[Route("api/proyectos")]
public class ProyectosController : ControllerBase
{
    private readonly IDatos _datos;

    public ProyectosController(IDatos datos)
    {
        _datos = datos;
    }

    [HttpGet]
    public IActionResult ObtenerProyectos()
    {
        return Ok(_datos.ProyectosTodos());
    }

    [HttpGet("{idProyecto:int}")]
    public IActionResult ObtenerProyecto(int idProyecto)
    {
        if (idProyecto <= 0)
        {
            return BadRequest();
        }

        var proyecto = _datos.LeerProyecto(idProyecto);
        if (proyecto is null)
        {
            return NotFound();
        }

        return Ok(proyecto);
    }
}