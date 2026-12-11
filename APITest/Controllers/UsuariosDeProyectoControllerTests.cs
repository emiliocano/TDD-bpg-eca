using System.Collections;
using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TDD_bpg_eca.API.Controllers;
using TPMP_bpg_eca.Nucleo.Modelo;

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
}