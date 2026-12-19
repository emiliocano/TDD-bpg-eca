using TDD_bpg_eca.API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TPMP_bpg_eca.Nucleo.Modelo;

namespace TDD_bpg_eca.API.Controllers.Test;

[TestClass]
public sealed class UsuariosControllerUnitTests
{

    private UsuariosController? _controller;

    [TestInitialize]
    public void Inicializar()
    {
        _controller = new UsuariosController();
    }


    // =========================================================
    // POST - CREAR USUARIO
    // =========================================================

    [TestMethod]
    public void Post_UsuarioValido_DevuelveResultadoCorrecto()
    {
        // Arrange
        Usuario nuevoUsuario = new Usuario(-1, "ManoloMartinez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");

        // Act
        IActionResult respuesta = _controller.Post(nuevoUsuario);


        // Assert 201
        Assert.IsNotNull(respuesta);
        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));

        CreatedAtActionResult resultado = (CreatedAtActionResult)respuesta;

        Usuario usuarioCreado = (Usuario)resultado.Value;

        Assert.IsNotNull(usuarioCreado);
        Assert.AreEqual("ManoloMartinez", usuarioCreado.CuentaUsuario);
        Assert.AreEqual("Manuel.Martinez@usuarios.com", usuarioCreado.EMail);
    }



    // =========================================================
    // POST - CREAR USUARIO CON DATOS INVÁLIDOS (MISMO CORREO)
    // =========================================================

    [TestMethod]
    public void Post_UsuarioNoValido_DevuelveConflict()
    {
        // Arrange
        Usuario nuevoUsuario = new Usuario(-1, "ManoloMartinezPerez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        IActionResult respuesta = _controller.Post(nuevoUsuario);

        nuevoUsuario = new Usuario(-1, "ManoloMartinezGarcia", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        // Act
        respuesta = _controller.Post(nuevoUsuario);

        // Assert 409 Conflict
        Assert.IsInstanceOfType(respuesta, typeof(ConflictResult));   
    }

    // =========================================================
    // POST - CREAR USUARIO CON DATOS INVÁLIDOS (NULL)
    // =========================================================

    [TestMethod]
    public void Post_UsuarioNull_DevuelveConflict()
    {
        // Arrange
        Usuario nuevoUsuario = null;

        // Act
        IActionResult respuesta = _controller.Post(nuevoUsuario);

        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    // =========================================================
    // POST - CREAR USUARIO CON ID ERRONEO
    // =========================================================

    [TestMethod]
    public void Post_UsuarioMalID_DevuelvebadRequest()
    {
        // Arrange
        Usuario nuevoUsuario1 = new Usuario(30, "JoseloMartinezGarcia", "Jose.Martinez@usuarios.com", "DemoLocal26!");
        // Mismos datos u id ok
        Usuario nuevoUsuario2 = new Usuario(-1, "JoseloMartinezGarcia", "Jose.Martinez@usuarios.com", "DemoLocal26!");

        // Act
        IActionResult respuesta1 = _controller.Post(nuevoUsuario1);
        IActionResult respuesta2 = _controller.Post(nuevoUsuario2);


        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta1, typeof(BadRequestResult));
        // Assert 201
        Assert.IsNotNull(respuesta2);
        Assert.IsInstanceOfType(respuesta2, typeof(CreatedAtActionResult));
    }

    // =========================================================
    // GET - OBTENER TODOS LOS USUARIOS
    // =========================================================

    [TestMethod]
    public void Get_SinFiltros_ExistenUsuarios_DevuelveOkConTodosLosUsuarios()
    {
        // Arrange
        // Datos contiene inicialmente dos usuarios:
        // Administrador y Tester.
        UsuariosController nuevoUC = new UsuariosController();

        // Act
        IActionResult respuesta = nuevoUC.Get();

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;

        IEnumerable<Usuario> usuarios = (IEnumerable<Usuario>)resultadoOk.Value;

        Assert.IsNotNull(usuarios);
        Assert.AreEqual(2, usuarios.Count());

    }

    // =========================================================
    // GET - OBTENER TODOS LOS USUARIOS CON FILTRO ACTIVOS
    // =========================================================
    
    [TestMethod]
    public void Get_ConFiltros_ExistenUsuarios_DevuelveOkConTodosLosUsuarios()
    {
        // Arrange
        // Datos contiene inicialmente dos usuarios:
        // Administrador y Tester.
        UsuariosController _nuevoUC = new UsuariosController();
        Usuario us1 = new Usuario(-1, "ManoloMartinezPerez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        Usuario us2 = new Usuario(-1, "MariaGarcia", "Maria.Garcia@usuarios.com", "DemoLocal26!");
        us1.Activa = false;
        _nuevoUC.Post(us1);
        _nuevoUC.Post(us2);


        // Act
        IActionResult respuestaActivos = _nuevoUC.Get(activos: true);
        IActionResult respuestaNoActivos = _nuevoUC.Get(activos: false);
        IActionResult respuestaTotales = _nuevoUC.Get();

        // Assert 200
        Assert.IsInstanceOfType(respuestaActivos, typeof(OkObjectResult));
        Assert.IsInstanceOfType(respuestaNoActivos, typeof(OkObjectResult));
        Assert.IsInstanceOfType(respuestaTotales, typeof(OkObjectResult));

        OkObjectResult resultadoOkActivos = (OkObjectResult)respuestaActivos;
        OkObjectResult resultadoOkNoActivos = (OkObjectResult)respuestaNoActivos;
        OkObjectResult resultadoOkTotales = (OkObjectResult)respuestaTotales;

        IEnumerable<Usuario> usuariosActivos = (IEnumerable<Usuario>)resultadoOkActivos.Value;
        IEnumerable<Usuario> usuariosNoActivos = (IEnumerable<Usuario>)resultadoOkNoActivos.Value;
        IEnumerable<Usuario> usuariosTotales = (IEnumerable<Usuario>)resultadoOkTotales.Value;

        Assert.IsNotNull(usuariosActivos);
        Assert.IsNotNull(usuariosNoActivos);
        Assert.IsNotNull(usuariosTotales);
        Assert.AreEqual(3, usuariosActivos.Count());
        Assert.AreEqual(1, usuariosNoActivos.Count());
        Assert.AreEqual(4, usuariosTotales.Count());
    }

    // =========================================================
    // GET - OBTENER USUARIO POR ID
    // =========================================================

    [TestMethod]
    public void Get_IdExistente_DevuelveOkConUsuario()
    {
        // Arrange
        int idUsuario = 1;

        // Act
        IActionResult respuesta = _controller.Get(idUsuario);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;

        Usuario usuario = (Usuario)resultadoOk.Value;

        Assert.IsNotNull(usuario);
        Assert.AreEqual(1, usuario.IdUsuario);
        Assert.AreEqual("admin", usuario.CuentaUsuario);
        Assert.AreEqual("uadmin@ubu.es", usuario.EMail);

        Assert.AreEqual(0, usuario.ListaPasswordsCount);
    }

    // =========================================================
    // GET - USUARIO INEXISTENTE
    // =========================================================

    [TestMethod]
    public void Get_IdInexistente_DevuelveNotFound()
    {
        // Arrange
        int idUsuario = 999;

        // Act
        IActionResult respuesta = _controller.Get(idUsuario);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }



//TODO: PUT modificar usuario
//TODO: DELETE modificar usuario
//TODO: POST modificar usuario
//TODO: PATCH modificar usuario

}

