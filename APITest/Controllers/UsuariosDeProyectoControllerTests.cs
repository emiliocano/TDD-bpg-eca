using System.Collections;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TDD_bpg_eca.API.Controllers;
using TPMP_bpg_eca.Nucleo.Modelo;
using System.Text.Json;

namespace TDD_bpg_eca.API.Controllers.Test;

[TestClass]
public sealed class UsuariosDeProyectoControllerTests
{
    [TestMethod]
    public void ObtenerUsuarios_ProyectoSinAsignaciones_DevuelveOkConListaVacia()
    {
        var datos = new Datos();
        var proyecto = new Proyecto { Nombre = "Proyecto de prueba" };
        datos.GuardarProyecto(proyecto);
        var controlador = new UsuariosDeProyectoController(datos);

        var respuesta = controlador.ObtenerUsuarios(proyecto.IdProyecto);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        Assert.IsInstanceOfType<IEnumerable>(resultado.Value);
        Assert.IsFalse(((IEnumerable)resultado.Value).Cast<object>().Any());
    }

    [TestMethod]
    public void ObtenerUsuarios_ProyectoInexistente_DevuelveNotFound()
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ObtenerUsuarios(int.MaxValue);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void ObtenerUsuarios_IdInvalido_DevuelveBadRequest(int idProyecto)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ObtenerUsuarios(idProyecto);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    [TestMethod]
    public void AsignarUsuario_DatosValidos_DevuelveCreated()
    {
        var controlador = new UsuariosDeProyectoController(new Datos());
        var solicitud = new SolicitudAsignarUsuario(1, 1);

        var respuesta = controlador.AsignarUsuario(1, solicitud);

        Assert.IsInstanceOfType<CreatedResult>(respuesta);
        var resultado = (CreatedResult)respuesta;
        Assert.AreEqual("/api/proyectos/1/usuarios/1/rol", resultado.Location);
    }

    [TestMethod]
    [DataRow(int.MaxValue, 1, 1)]
    [DataRow(1, int.MaxValue, 1)]
    [DataRow(1, 1, int.MaxValue)]
    public void AsignarUsuario_FaltaProyectoUsuarioORol_DevuelveNotFound(
        int idProyecto, int idUsuario, int idRol)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());
        var solicitud = new SolicitudAsignarUsuario(idUsuario, idRol);

        var respuesta = controlador.AsignarUsuario(idProyecto, solicitud);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    public void AsignarUsuario_UsuarioYaAsignado_DevuelveConflict()
    {
        var datos = new Datos();
        var otroRol = new Rol("Revisor");
        datos.GuardarRol(otroRol);

        var controlador = new UsuariosDeProyectoController(datos);
        controlador.AsignarUsuario(1, new SolicitudAsignarUsuario(1, 1));

        var otroControlador = new UsuariosDeProyectoController(datos);
        var respuesta = otroControlador.AsignarUsuario(
            1, new SolicitudAsignarUsuario(1, otroRol.IdRol));

        Assert.IsInstanceOfType<ConflictResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0, 1, 1)]
    [DataRow(1, 0, 1)]
    [DataRow(1, 1, -1)]
    public void AsignarUsuario_IdInvalido_DevuelveBadRequest(
        int idProyecto, int idUsuario, int idRol)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());
        var solicitud = new SolicitudAsignarUsuario(idUsuario, idRol);

        var respuesta = controlador.AsignarUsuario(idProyecto, solicitud);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    [TestMethod]
    public void ObtenerUsuarios_DevuelveSoloLosAsignadosAlProyectoSolicitado()
    {
        var datos = new Datos();
        var otroProyecto = new Proyecto { Nombre = "Otro proyecto" };
        datos.GuardarProyecto(otroProyecto);

        Assert.AreEqual(
            ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));
        Assert.AreEqual(
            ResultadoAsignacion.Creada,
            datos.AsignarUsuarioAProyecto(otroProyecto.IdProyecto, 2, 1));

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.ObtenerUsuarios(1);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        var usuarios = JsonSerializer.SerializeToElement(
            resultado.Value, JsonSerializerOptions.Web);

        Assert.AreEqual(1, usuarios.GetArrayLength());
        Assert.AreEqual(1, usuarios[0].GetProperty("idUsuario").GetInt32());
    }

    [TestMethod]
    public void ObtenerRol_UsuarioEnDosProyectos_DevuelveElRolDelProyectoConsultado()
    {
        var datos = new Datos();
        var otroProyecto = new Proyecto { Nombre = "Otro proyecto" };
        var otroRol = new Rol("Revisor");
        datos.GuardarProyecto(otroProyecto);
        datos.GuardarRol(otroRol);

        Assert.AreEqual(
            ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));
        Assert.AreEqual(
            ResultadoAsignacion.Creada,
            datos.AsignarUsuarioAProyecto(otroProyecto.IdProyecto, 1, otroRol.IdRol));

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.ObtenerRol(otroProyecto.IdProyecto, 1);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        Assert.IsInstanceOfType<Rol>(resultado.Value);

        var rol = (Rol)resultado.Value;
        Assert.AreEqual(otroRol.IdRol, rol.IdRol);
        Assert.AreEqual("Revisor", rol.Nombre);
    }

    [TestMethod]
    [DataRow(1, 2)]            // Usuario existente sin asignación
    [DataRow(int.MaxValue, 1)] // Proyecto inexistente
    [DataRow(1, int.MaxValue)] // Usuario inexistente
    public void ObtenerRol_NoHayAsignacionParaLaPareja_DevuelveNotFound(
        int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ObtenerRol(idProyecto, idUsuario);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(1, -1)]
    public void ObtenerRol_IdInvalido_DevuelveBadRequest(int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ObtenerRol(idProyecto, idUsuario);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }


    [TestMethod]
    public void CambiarRol_UsuarioEnDosProyectos_ActualizaSoloElProyectoIndicado()
    {
        var datos = new Datos();
        var otroProyecto = new Proyecto { Nombre = "Otro proyecto" };
        var nuevoRol = new Rol("Revisor");
        datos.GuardarProyecto(otroProyecto);
        datos.GuardarRol(nuevoRol);

        Assert.AreEqual(
            ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));
        Assert.AreEqual(
            ResultadoAsignacion.Creada,
            datos.AsignarUsuarioAProyecto(otroProyecto.IdProyecto, 1, 1));

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.CambiarRol(
            1, 1, new SolicitudCambiarRol(nuevoRol.IdRol));

        Assert.IsInstanceOfType<NoContentResult>(respuesta);

        var rolActualizado = datos.LeerRolDeUsuarioEnProyecto(1, 1);
        var rolEnOtroProyecto = datos.LeerRolDeUsuarioEnProyecto(otroProyecto.IdProyecto, 1);
        Assert.IsNotNull(rolActualizado);
        Assert.IsNotNull(rolEnOtroProyecto);
        Assert.AreEqual(nuevoRol.IdRol, rolActualizado.IdRol);
        Assert.AreEqual(1, rolEnOtroProyecto.IdRol);
    }

    [TestMethod]
    [DataRow(1, 2, 1)]            // Usuario existente sin asignación
    [DataRow(int.MaxValue, 1, 1)] // Proyecto inexistente
    [DataRow(1, int.MaxValue, 1)] // Usuario inexistente
    [DataRow(1, 1, int.MaxValue)] // Rol inexistente
    public void CambiarRol_NoSePuedeLocalizarLaAsignacionOElRol_DevuelveNotFound(
        int idProyecto, int idUsuario, int idRol)
    {
        var datos = new Datos();
        Assert.AreEqual(
            ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.CambiarRol(
            idProyecto, idUsuario, new SolicitudCambiarRol(idRol));

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0, 1, 1)]
    [DataRow(1, 0, 1)]
    [DataRow(1, 1, -1)]
    public void CambiarRol_IdInvalido_DevuelveBadRequest(
        int idProyecto, int idUsuario, int idRol)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());
        var respuesta = controlador.CambiarRol(
            idProyecto, idUsuario, new SolicitudCambiarRol(idRol));

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    [TestMethod]
    public void QuitarUsuario_EliminaSoloLaAsignacionDelProyectoIndicado()
    {
        var datos = new Datos();
        var otroProyecto = new Proyecto { Nombre = "Otro proyecto" };
        datos.GuardarProyecto(otroProyecto);

        Assert.AreEqual(
            ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));
        Assert.AreEqual(
            ResultadoAsignacion.Creada,
            datos.AsignarUsuarioAProyecto(otroProyecto.IdProyecto, 1, 1));

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.QuitarUsuario(1, 1);

        Assert.IsInstanceOfType<NoContentResult>(respuesta);
        Assert.IsNull(datos.LeerRolDeUsuarioEnProyecto(1, 1));
        Assert.IsNotNull(datos.LeerUsuario(1));

        var rolEnOtroProyecto = datos.LeerRolDeUsuarioEnProyecto(
            otroProyecto.IdProyecto, 1);
        Assert.IsNotNull(rolEnOtroProyecto);
        Assert.AreEqual(1, rolEnOtroProyecto.IdRol);
    }

    [TestMethod]
    [DataRow(1, 2)]            // Usuario existente sin asignación
    [DataRow(int.MaxValue, 1)] // Proyecto inexistente
    [DataRow(1, int.MaxValue)] // Usuario inexistente
    public void QuitarUsuario_AsignacionInexistente_DevuelveNotFound(
        int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.QuitarUsuario(idProyecto, idUsuario);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(1, -1)]
    public void QuitarUsuario_IdInvalido_DevuelveBadRequest(
        int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.QuitarUsuario(idProyecto, idUsuario);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

    public static IEnumerable<(
    bool UsuarioActivo,
    bool ProyectoActivo,
    bool Asignado,
    bool AccesoEsperado)> CasosDeAccesoDesdeCsv()
    {
        var ruta = Path.Combine(AppContext.BaseDirectory, "DatosPrueba", "AccesoProyecto.csv");

        foreach (var linea in File.ReadLines(ruta).Skip(1))
        {
            var campos = linea.Split(',');
            yield return (
                bool.Parse(campos[0]),
                bool.Parse(campos[1]),
                bool.Parse(campos[2]),
                bool.Parse(campos[3]));
        }
    }

    [TestMethod]
    [DynamicData(nameof(CasosDeAccesoDesdeCsv))]

    public void ComprobarAcceso_DevuelveElResultadoEsperado(
    bool usuarioActivo, bool proyectoActivo, bool asignado, bool accesoEsperado)
    {
        var datos = new Datos();

        if (asignado)
        {
            Assert.AreEqual(
                ResultadoAsignacion.Creada, datos.AsignarUsuarioAProyecto(1, 1, 1));
        }

        var usuario = datos.LeerUsuario(1);
        var proyecto = datos.LeerProyecto(1);
        Assert.IsNotNull(usuario);
        Assert.IsNotNull(proyecto);

        usuario.Activa = usuarioActivo;
        proyecto.Activo = proyectoActivo;

        var controlador = new UsuariosDeProyectoController(datos);
        var respuesta = controlador.ComprobarAcceso(1, 1);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        var contenido = JsonSerializer.SerializeToElement(
            resultado.Value, JsonSerializerOptions.Web);

        Assert.AreEqual(accesoEsperado, contenido.GetProperty("acceso").GetBoolean());
    }

    [TestMethod]
    [DataRow(int.MaxValue, 1)]
    [DataRow(1, int.MaxValue)]
    public void ComprobarAcceso_UsuarioOProyectoInexistente_DevuelveNotFound(
        int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ComprobarAcceso(idProyecto, idUsuario);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0, 1)]
    [DataRow(1, -1)]
    public void ComprobarAcceso_IdInvalido_DevuelveBadRequest(
        int idProyecto, int idUsuario)
    {
        var controlador = new UsuariosDeProyectoController(new Datos());

        var respuesta = controlador.ComprobarAcceso(idProyecto, idUsuario);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }

}