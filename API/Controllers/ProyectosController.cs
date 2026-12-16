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
        return StatusCode(501);
    }

    [HttpGet("{idProyecto:int}")]
    public IActionResult ObtenerProyecto(int idProyecto)
    {
        return StatusCode(501);
    }
}