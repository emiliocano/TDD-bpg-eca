using BackEnd;
using Microsoft.AspNetCore.Mvc;

namespace TDD_bpg_eca.API.Controllers;

[ApiController]
[Route("api/proyectos/{idProyecto:int}/usuarios")]
public class UsuariosDeProyectoController : ControllerBase
{
    private readonly IDatos _datos;

    public UsuariosDeProyectoController(IDatos datos)
    {
        _datos = datos;
    }

    [HttpGet]
    public IActionResult ObtenerUsuarios(int idProyecto)
    {
        return StatusCode(501);
    }
}