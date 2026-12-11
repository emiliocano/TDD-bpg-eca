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
}