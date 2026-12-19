using BackEnd;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TDD_bpg_eca.API.Controllers;
using TPMP_bpg_eca.Nucleo.Modelo;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        // Act
        IActionResult respuesta = _controller.PostCreaUsuario("ManoloMartinez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");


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
        IActionResult respuesta = _controller.PostCreaUsuario("ManoloMartinezPerez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");

        // Act
        respuesta = _controller.PostCreaUsuario("ManoloMartinezGarcia", "Manuel.Martinez@usuarios.com", "DemoLocal26!");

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

        // Act
        IActionResult respuesta1 = _controller.PostCreaUsuario(null, "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        IActionResult respuesta2 = _controller.PostCreaUsuario("ManoloMartinezGarcia", null, "DemoLocal26!");
        IActionResult respuesta3 = _controller.PostCreaUsuario("ManoloMartinezGarcia", "Manuel.Martinez@usuarios.com", null);

        // Assert 400 Bad Request
        Assert.IsInstanceOfType(respuesta1, typeof(BadRequestResult));
        Assert.IsInstanceOfType(respuesta2, typeof(BadRequestResult));
        Assert.IsInstanceOfType(respuesta3, typeof(BadRequestResult));
    }

    // =========================================================
    // POST - CREAR USUARIO CON ID ERRONEO
    // =========================================================

//    [TestMethod]
//    public void Post_UsuarioMalID_DevuelvebadRequest()
//    {
//        // Arrange
//        Usuario nuevoUsuario1 = new Usuario(30, "JoseloMartinezGarcia", /"Jose.Martinez@usuarios.com", /"DemoLocal26!");
//        // Mismos datos u id ok
//        Usuario nuevoUsuario2 = new Usuario(-1, "JoseloMartinezGarcia", /"Jose.Martinez@usuarios.com", /"DemoLocal26!");
//
//        // Act
//        IActionResult respuesta1 = _controller.PostCreaUsuario(nuevoUsuario1);
//        IActionResult respuesta2 = _controller.PostCreaUsuario(nuevoUsuario2);
//
//
//        // Assert 400 Bad Request
//        Assert.IsInstanceOfType(respuesta1, typeof(BadRequestResult));
//        // Assert 201
//        Assert.IsNotNull(respuesta2);
//        Assert.IsInstanceOfType(respuesta2, typeof(CreatedAtActionResult));
//    }

    // =========================================================
    // POST - CREAR USUARIO CON CONTRASEÑA NO VALIDA
    // =========================================================



    [TestMethod]
    [DataRow(null)]
    [DataRow("ClaveSegu1!")]
    [DataRow("clavesegur1!")]
    [DataRow("CLAVESEGUR1!")]
    [DataRow("ClaveSegura!")]
    [DataRow("ClaveSegur12")]
    [DataRow("")]

    public void Post_Usuario_ClaveNoValida_DevuelveUnautorized(string clave)
    {
        // Arrange
        
        // Act
        IActionResult respuesta = _controller.PostCreaUsuario("JoseGarcia", "Jose.G@usuarios.com", clave);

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
        _nuevoUC.PostCreaUsuario("ManoloMartinezPerez", "Manuel.Martinez@usuarios.com", "DemoLocal26!");
        _nuevoUC.PostCreaUsuario("MariaGarcia", "Maria.Garcia@usuarios.com", "DemoLocal26!");

        Usuario us1 = (Usuario)((OkObjectResult)_nuevoUC.Get(3)).Value;
        us1.Activa = false;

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

    // =========================================================
    // PUT - USUARIO
    // =========================================================

    [TestMethod]
    public void Put_ModificaUsuario_DevuelveOk()
    {
        // Arrange
        IActionResult r  = _controller.Get(1);
        Usuario us       = (Usuario)((OkObjectResult)r).Value;
        string cuenta    = us.CuentaUsuario;
        string nombre    = "nombre_nuevo";
        string apellido1 = "ap1_nuevo";
        string apellido2 = "ap2_nuevo";
        string Email     = "email_nuevo@n.com";
        bool   activa    = false;

        us.Nombre                 = nombre;
        us.PrimerApellidoUsuario  = apellido1;
        us.SegundoApellidoUsuario = apellido2;
        us.EMail                  = Email;
        us.Activa                 = activa;

        // Act
        IActionResult respuesta = _controller.PutModificaUsuario(us);
        r = _controller.Get(1);
        Usuario us2 = (Usuario)((OkObjectResult)r).Value;

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkResult));
        Assert.AreEqual(cuenta, us2.CuentaUsuario);
        Assert.AreEqual(nombre, us2.Nombre);
        Assert.AreEqual(apellido1, us2.PrimerApellidoUsuario);
        Assert.AreEqual(apellido2, us2.SegundoApellidoUsuario);
        Assert.AreEqual(Email, us2.EMail);
        Assert.AreEqual(activa, us2.Activa);

    }

    // =========================================================
    // PUT - USUARIO INEXISTENTE
    // =========================================================

    [TestMethod]
    public void Put_ModificaUsuario_DevuelveNotFound()
    {
        // Arrange
        IActionResult r = _controller.Get(1);
        Usuario us = (Usuario)((OkObjectResult)r).Value;

        us.IdUsuario = 888;

        // Act
        IActionResult respuesta = _controller.PutModificaUsuario(us);
        r = _controller.Get(1);
        Usuario us2 = (Usuario)((OkObjectResult)r).Value;

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // DELETE - USUARIO NORMAL
    // =========================================================

    [TestMethod]
    public void Delete_ModificaUsuario_DevuelveOk()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        UsuariosController _nuevoUC = new UsuariosController();

        // Act
        IActionResult respuesta = _controller.Delete(1);
        IActionResult respuesta2 = _controller.Get(1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta, typeof(OkResult));
        // Assert 404
        Assert.IsInstanceOfType(respuesta2, typeof(NotFoundResult));
    }

    // =========================================================
    // DELETE - USUARIO INEXISTENTE
    // =========================================================

    [TestMethod]
    public void Delete_ModificaUsuarioInexistente_DevuelveNotFound()
    {
        // Arrange

        // Act
        IActionResult respuesta = _controller.Delete(999);

        // Assert 404
        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // DELETE - USUARIO DOS VECES
    // =========================================================

    [TestMethod]
    public void Delete_ModificaUsuarioDosVeces_DevuelveNotFound()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        UsuariosController _nuevoUC = new UsuariosController();

        // Act
        IActionResult respuesta1 = _controller.Delete(1);
        IActionResult respuesta2 = _controller.Delete(1);

        // Assert 200
        Assert.IsInstanceOfType(respuesta1, typeof(OkResult));
        // Assert 404
        Assert.IsInstanceOfType(respuesta2, typeof(NotFoundResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredenciales_DevuelveOk()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = "admin";
        string clave = "DemoLocal26!";

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 204
        Assert.IsInstanceOfType(respuesta, typeof(NoContentResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES ERRONEAS
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredencialesErroneas_DevuelveOk()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = "admin";
        string clave = "DemoLocal26!erronea";

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 401
        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES ERRONEAS
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredencialesErroneas_DevuelveUnauthorized()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = "admin";
        string clave = "DemoLocal26!erronea";

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 401
        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES USUARIO NO EXISTE
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredencialesUsuarioNoExiste_DevuelveUnauthrized()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = "adminInexistente";
        string clave = "DemoLocal26!";

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 401
        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES USUARIO NULL
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredencialesUsuarioNull_DevuelveUnauthrized()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = null;
        string clave = "DemoLocal26!";

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 401
        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedResult));
    }

    // =========================================================
    // POST - VALIDAR CREDENCIALES CLAVE NULL
    // =========================================================

    [TestMethod]
    public void Post_ValidaCredencialesClaveNull_DevuelveUnauthrized()
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();
        string cuenta = "admin";
        string clave = null;

        // Act
        IActionResult respuesta = _controller.PostValidar(cuenta, clave);

        // Assert 401
        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedResult));
    }

    // =========================================================
    // PATCH - CAMBIAR CLAVE
    // =========================================================

    [TestMethod]

    [DataRow("admin"  , "DemoLocal26!", null          , typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", "ClaveSegu1!" , typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", "clavesegur1!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", "CLAVESEGUR1!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", "ClaveSegura!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", "ClaveSegur12", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "DemoLocal26!", ""            , typeof(BadRequestResult), typeof(UnauthorizedResult))]

    [DataRow("admMalo", "DemoLocal26!", "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , "claveMala"   , "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow(""       , "DemoLocal26!", "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , ""            , "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow(null     , "DemoLocal26!", "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]
    [DataRow("admin"  , null          , "DemoLocal27!", typeof(BadRequestResult), typeof(UnauthorizedResult))]

    [DataRow("admin"  , "DemoLocal26!", "DemoLocal27!", typeof(NoContentResult) , typeof(NoContentResult)   )]
    
    public void Post_CambiarClave_DevuelveNoContentResultOBadRequest(string cuenta, string claveAtigua, string claveNueva, Type tipo, Type tipoCheck)
    {
        // Arrange
        // Al inicializar datos se crean dos usuarios con IDs 1 y 2
        // cuenta "admin", clave "DemoLocal26!"
        UsuariosController _nuevoUC = new UsuariosController();

        // Act
        IActionResult respuesta1 = _nuevoUC.PostCambiaPassword(cuenta, claveAtigua, claveNueva);
        IActionResult respuesta2 = _nuevoUC.PostValidar(cuenta, claveNueva);

        // Assert 204 / 400 / 401
        Assert.IsInstanceOfType(respuesta1, tipo);
        Assert.IsInstanceOfType(respuesta2, tipoCheck);
    }
}

