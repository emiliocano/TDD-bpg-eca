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

        if (idProyecto <= 0)
        {
            return BadRequest();
        }

        if (_datos.LeerProyecto(idProyecto) is null)
        {
            return NotFound();
        }

        return Ok(Array.Empty<object>());
    }

    [HttpPost]
    public IActionResult AsignarUsuario(
        int idProyecto, [FromBody] SolicitudAsignarUsuario solicitud)
    {
        return StatusCode(501);
    }
}
    public sealed record SolicitudAsignarUsuario(int IdUsuario, int IdRol);
