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

        var usuarios = _datos.LeerUsuariosDeProyecto(idProyecto);

        if (usuarios is null)
        {
            return NotFound();
        }

        return Ok(usuarios.Select(usuario => new
        {
            usuario.IdUsuario,
            usuario.Nombre,
            usuario.Apellidos
        }).ToArray());
    }

    [HttpGet("{idUsuario:int}/rol")]
    public IActionResult ObtenerRol(int idProyecto, int idUsuario)
    {
        if (idProyecto <= 0 || idUsuario <= 0)
        {
            return BadRequest();
        }

        var rol = _datos.LeerRolDeUsuarioEnProyecto(idProyecto, idUsuario);
        if (rol is null)
        {
            return NotFound();
        }

        return Ok(rol);
    }

    [HttpPut("{idUsuario:int}/rol")]
    public IActionResult CambiarRol(
    int idProyecto, int idUsuario, [FromBody] SolicitudCambiarRol? solicitud)
    {
        if (solicitud is null || idProyecto <= 0 ||
    idUsuario <= 0 || solicitud.IdRol <= 0)
        {
            return BadRequest();
        }

        bool actualizado = _datos.CambiarRolDeUsuarioEnProyecto(
            idProyecto, idUsuario, solicitud.IdRol);

        if (!actualizado)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{idUsuario:int}")]
    public IActionResult QuitarUsuario(int idProyecto, int idUsuario)
    {
        if (idProyecto <= 0 || idUsuario <= 0)
        {
            return BadRequest();
        }

        if (!_datos.QuitarUsuarioDeProyecto(idProyecto, idUsuario))
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpGet("{idUsuario:int}/acceso")]
    public IActionResult ComprobarAcceso(int idProyecto, int idUsuario)
    {
        if (idProyecto <= 0 || idUsuario <= 0)
        {
            return BadRequest();
        }

        bool? acceso = _datos.TieneAccesoAProyecto(idProyecto, idUsuario);
        if (acceso is null)
        {
            return NotFound();
        }

        return Ok(new { acceso = acceso.Value });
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

    public sealed record SolicitudCambiarRol(int IdRol);
