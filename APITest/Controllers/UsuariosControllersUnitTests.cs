using TDD_bpg_eca.API.Controllers;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TPMP_bpg_eca.Nucleo.Modelo;

namespace TDD_bpg_eca.API.Controllers.Test;

[TestClass]
public sealed class UsuariosControllerUnitTests
{

    private UsuariosController _controller;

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
        Usuario nuevoUsuario = new Usuario(100, "ManoloMartinez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");

        // Act
        IActionResult respuesta = _controller.Post(nuevoUsuario);


        // Assert 201
        Assert.IsNotNull(respuesta);
        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));

        CreatedAtActionResult resultado = (CreatedAtActionResult)respuesta;

        Usuario usuarioCreado = (Usuario)resultado.Value;

        Assert.IsNotNull(usuarioCreado);
        Assert.AreEqual(100, usuarioCreado.IdUsuario);
        Assert.AreEqual("ManoloMartinez", usuarioCreado.Nombre);
        Assert.AreEqual("Manuel.Martinez@usuarios.com", usuarioCreado.Apellidos);
        Assert.AreEqual("DemoLocal26!", usuarioCreado.EMail);
    }


    // =========================================================
    // POST - CREAR USUARIO CON DATOS INVÁLIDOS (MISMO CORREO)
    // =========================================================

    [TestMethod]
    public void Post_UsuarioNoValido_DevuelveConflict()
    {
        // Arrange
        Usuario nuevoUsuario = new Usuario(100, "ManoloMartinezPerez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        IActionResult respuesta = _controller.Post(nuevoUsuario);

        nuevoUsuario = new Usuario(101, "ManoloMartinezGarcia", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        // Act
        respuesta = _controller.Post(nuevoUsuario);

        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));   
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
    // GET - OBTENER TODOS LOS USUARIOS
    // =========================================================

    [TestMethod]
    public void Get_SinFiltros_ExistenUsuarios_DevuelveOkConTodosLosUsuarios()
    {
        // Arrange
        // Datos contiene inicialmente dos usuarios:
        // Administrador y Tester.

        // Act
        IActionResult respuesta = _controller.Get();

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));

        OkObjectResult resultadoOk = (OkObjectResult)respuesta;

        IEnumerable<Usuario> usuarios = (IEnumerable<Usuario>)resultadoOk.Value;

        Assert.IsNotNull(usuarios);
        Assert.AreEqual(2, usuarios.Count());

        /// Debieramos comprobar todos los atributos de al menos un usuario, 
        /// pero por simplicidad solo comprobamos al leer un usuario por id.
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
// TODO: poner los nombres, mails etc adecuados para las pruebas
        Assert.AreEqual(1, usuario.IdUsuario);
        Assert.AreEqual("Administrador", usuario.Nombre);
        Assert.AreEqual("Sistema General", usuario.Apellidos);
        Assert.AreEqual("uadmin@ubu.es", usuario.EMail);

// TODO: añadir los atributos a evaluar de acuerodo con la especificacion 
        Assert.IsTrue(usuario.TieneCredencialesConfiguradas);
        Assert.IsTrue(usuario.Activa);

        Assert.AreEqual(0, usuario.IntentosErroneos);
// TODO: definir las fechas que tendria que devover usuario para que cuadren
        Assert.AreEqual(DateTime.MinValue, usuario.FechaUltimoAcceso);
        Assert.AreEqual(DateTime.MinValue, usuario.BloquearAccesoHasta);
        Assert.AreEqual(DateTime.MinValue, usuario.UltimoCambioPassword);

        Assert.IsTrue(usuario.TieneCredencialesConfiguradas);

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
}

