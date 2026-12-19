using BackEnd;
using Microsoft.AspNetCore.Mvc;
using TPMP_bpg_eca.Nucleo.Modelo;

namespace TDD_bpg_eca.API.Controllers;

[ApiController]
[Route("api/[controller]")]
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
    public IActionResult Post(Usuario nuevoUsuario)
    {
        if (nuevoUsuario == null)
        {
            return BadRequest();
        }
        foreach (Usuario u in _datos.Usuarios.Values)
        {
            if (u.EMail == nuevoUsuario.EMail)
            {
                return Conflict();
            }
        }
        Usuario resultado = _datos.GuardarUsuario(nuevoUsuario);
        return CreatedAtAction(nameof(Post), new {id = nuevoUsuario.IdUsuario}, nuevoUsuario);
    }

    [HttpPost]
    public IActionResult Post(string cuenta, string clave)
    {
        throw new NotImplementedException();
    }

    [HttpPost]
    public IActionResult Post(string cuenta, string claveAtigua, string claveNueva)
    {
        throw new NotImplementedException();
    }

    [HttpPut]
    public IActionResult Put(Usuario usuario)
    {
        throw new NotImplementedException();
    }

    [HttpDelete]
    public IActionResult Delete(int v)
    {
        throw new NotImplementedException();
    }

}

