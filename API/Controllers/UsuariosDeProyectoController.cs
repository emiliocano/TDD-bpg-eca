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
     int idProyecto, [FromBody] SolicitudAsignarUsuario? solicitud)
    {
        if (solicitud is null || idProyecto <= 0 ||
            solicitud.IdUsuario <= 0 || solicitud.IdRol <= 0)
        {
            return BadRequest();
        }

        var resultado = _datos.AsignarUsuarioAProyecto(
            idProyecto, solicitud.IdUsuario, solicitud.IdRol);

        return resultado switch
        {
            ResultadoAsignacion.Creada => Created(
                $"/api/proyectos/{idProyecto}/usuarios/{solicitud.IdUsuario}/rol",
                new { idProyecto, solicitud.IdUsuario, solicitud.IdRol }),
            ResultadoAsignacion.ReferenciaInexistente => NotFound(),
            ResultadoAsignacion.UsuarioYaAsignado => Conflict(),
            _ => Problem()
        };
    }
}
    public sealed record SolicitudAsignarUsuario(int IdUsuario, int IdRol);
