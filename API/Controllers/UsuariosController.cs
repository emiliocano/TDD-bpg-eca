using BackEnd;
using Microsoft.AspNetCore.Mvc;
using TPMP_bpg_eca.Nucleo.Modelo;
using TPMP_bpg_eca.Nucleo.Seguridad;

namespace TDD_bpg_eca.API.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly Datos _datos;
        
    public UsuariosController()
    {
        _datos = new Datos ();
    }

    [HttpGet]
    public IActionResult Get([FromQuery] bool? activos = null)
    {

        List<Usuario> listaUsuarios;
        if (activos.HasValue)
        {
            listaUsuarios = _datos.Usuarios.Values
                .Where(u => u.Activa == activos).ToList();
        }
        else
        {
            listaUsuarios = _datos.Usuarios.Values.ToList();
        }

        return Ok(listaUsuarios);
    }

    [HttpGet("{idUsuario}")]
    public IActionResult Get(int idUsuario)
    {
        Usuario usuario = _datos.LeerUsuario(idUsuario);
        if (usuario == default!)
        {
            return NotFound();
        }

        return Ok(usuario);
    }

    [HttpPost]
    public IActionResult PostCreaUsuario(string cuenta, string email, string clave)
    {
        if (clave == null)
        {
            return BadRequest();
        }
        if (cuenta == null)
        {
            return BadRequest();
        }
        if (email == null)
        {
            return BadRequest();
        }
        if (!ServicioContrasenas.EsValida(clave))
        {
            return BadRequest();
        }

        foreach (Usuario u in _datos.Usuarios.Values)
        {
            if (email == u.EMail)
            {
                return Conflict();
            }
        }

        Usuario nuevoUsuario = new Usuario(-1, cuenta, email, clave);
        Usuario resultado = _datos.GuardarUsuario(nuevoUsuario);

        return CreatedAtAction(nameof(PostCreaUsuario), new {id = nuevoUsuario.IdUsuario}, nuevoUsuario);
    }

    [HttpPost("validar")]
    public IActionResult PostValidar(string cuenta, string clave)
    {
        foreach (Usuario u in _datos.Usuarios.Values)
        {
            if (u.CuentaUsuario == cuenta)
            {
                if (u.CompruebaPassword(clave)) 
                {
                    return NoContent();
                }
                else 
                {
                    return Unauthorized();
                }
            }
        }
        return Unauthorized();
    }

    [HttpPost("cambiapassword")]
    public IActionResult PostCambiaPassword(string cuenta, string claveAtigua, string claveNueva)
    {
        if (!ServicioContrasenas.EsValida(claveNueva))
        {
            return BadRequest();
        }
        foreach (Usuario u in _datos.Usuarios.Values)
        {
            if (u.CuentaUsuario == cuenta)
            {
                if(u.CambiaPassword(claveAtigua, claveNueva))
                {
                    return NoContent();
                }
                else
                {
                    return BadRequest();
                }
            }
        }
        return BadRequest();
    }

    [HttpPut]
    public IActionResult PutModificaUsuario(Usuario usuario)
    {
        try
        {
            _datos.GuardarUsuario(usuario);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound();
        }
        return Ok();

    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_datos.EliminarUsuario(id) != null)
        {
            return Ok();
        }
        else 
        {
            return NotFound();
        }
    }

}

