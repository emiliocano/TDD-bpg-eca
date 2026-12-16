using BackEnd;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TDD_bpg_eca.API.Controllers;
using TPMP_bpg_eca.Nucleo.Modelo;

namespace TDD_bpg_eca.API.Controllers.Test;

[TestClass]
public sealed class ProyectosControllerTests
{
    [TestMethod]
    public void ObtenerProyectos_HayProyectos_DevuelveTodos()
    {
        var datos = new Datos();
        var otroProyecto = new Proyecto
        {
            Nombre = "Proyecto archivado",
            Activo = false
        };
        datos.GuardarProyecto(otroProyecto);
        var controlador = new ProyectosController(datos);

        var respuesta = controlador.ObtenerProyectos();

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        Assert.IsInstanceOfType<IEnumerable<Proyecto>>(resultado.Value);

        var proyectos = ((IEnumerable<Proyecto>)resultado.Value).ToArray();
        CollectionAssert.AreEquivalent(
            new[] { 1, otroProyecto.IdProyecto },
            proyectos.Select(proyecto => proyecto.IdProyecto).ToArray());
    }

    [TestMethod]
    public void ObtenerProyectos_SinProyectos_DevuelveListaVacia()
    {
        var datos = new Datos();
        datos.EliminarProyecto(1);
        var controlador = new ProyectosController(datos);

        var respuesta = controlador.ObtenerProyectos();

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        Assert.IsInstanceOfType<IEnumerable<Proyecto>>(resultado.Value);

        var proyectos = (IEnumerable<Proyecto>)resultado.Value;
        Assert.IsFalse(proyectos.Any());
    }

    [TestMethod]
    public void ObtenerProyecto_Existe_DevuelveElProyectoSolicitado()
    {
        var datos = new Datos();
        var proyecto = new Proyecto
        {
            Nombre = "Proyecto de prueba",
            Siglas = "PRU"
        };
        datos.GuardarProyecto(proyecto);
        var controlador = new ProyectosController(datos);

        var respuesta = controlador.ObtenerProyecto(proyecto.IdProyecto);

        Assert.IsInstanceOfType<OkObjectResult>(respuesta);
        var resultado = (OkObjectResult)respuesta;
        Assert.IsInstanceOfType<Proyecto>(resultado.Value);

        var devuelto = (Proyecto)resultado.Value;
        Assert.AreEqual(proyecto.IdProyecto, devuelto.IdProyecto);
        Assert.AreEqual("Proyecto de prueba", devuelto.Nombre);
        Assert.AreEqual("PRU", devuelto.Siglas);
    }

    [TestMethod]
    public void ObtenerProyecto_NoExiste_DevuelveNotFound()
    {
        var controlador = new ProyectosController(new Datos());

        var respuesta = controlador.ObtenerProyecto(int.MaxValue);

        Assert.IsInstanceOfType<NotFoundResult>(respuesta);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void ObtenerProyecto_IdInvalido_DevuelveBadRequest(int idProyecto)
    {
        var controlador = new ProyectosController(new Datos());

        var respuesta = controlador.ObtenerProyecto(idProyecto);

        Assert.IsInstanceOfType<BadRequestResult>(respuesta);
    }
}