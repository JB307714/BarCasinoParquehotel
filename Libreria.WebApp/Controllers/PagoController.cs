using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.WebApp.Filtros;
using Libreria.WebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers;

[LogueadoAuthorize]
public class PagoController : Controller
{
    private ICUAltaPago _cuAltaPago;
    private ICUListarGastos _cuListarTipoGasto;
    private ICUObtenerMetodos _cuObtenerMetodos;
    private ICUListarPagosMensuales _cuListarPagosMensuales;
    private ICUObtenerUsauriosConPago _cuObtenerUsauriosConPago;

    public PagoController(ICUAltaPago cuAltaPago, ICUObtenerMetodos cuObtenerMetodos, ICUListarGastos cuListarTipoGasto,
        ICUListarPagosMensuales cuListarPagosMensuales,
        ICUObtenerUsauriosConPago cuObtenerUsuarios)
    {
        _cuAltaPago = cuAltaPago;

        _cuListarTipoGasto = cuListarTipoGasto;

        _cuObtenerMetodos = cuObtenerMetodos;

        _cuListarPagosMensuales = cuListarPagosMensuales;
        
        _cuObtenerUsauriosConPago = cuObtenerUsuarios;
        
        



    }

    // GET
    public IActionResult Index()
    {
        return View();
    }


    public IActionResult Create()
    {
        var dto = new DTOAltaPago();
        dto.TipoGastos = _cuListarTipoGasto.TipoGastos();
        dto.MetodoPago = _cuObtenerMetodos.ObtenerMetodoPagos();
        return View(dto);

    }

    [HttpPost]
    public IActionResult Create(DTOAltaPago dto)
    {
        try
        {
            var idUsuario = HttpContext.Session.GetInt32("LogueadoIdUsuario");
            if (idUsuario == null)
            {
                // Redirigir si no está logueado
                return RedirectToAction("Login", "Auth");
            }

            dto.IdUsuario = (int)idUsuario;

            _cuAltaPago.AltaPago(dto);

        }
        catch (DatosInvalidosException e)
        {
            ViewBag.msg = "Los datos no son validos";
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

        DTOAltaPago dtos = new DTOAltaPago();
        dtos.MetodoPago = _cuObtenerMetodos.ObtenerMetodoPagos();
        dtos.TipoGastos = _cuListarTipoGasto.TipoGastos();

        return View(dtos);
    }

    public IActionResult Mensual()
    {
        return View(new PagosMensualesVM());
    }

    [HttpPost]
    public IActionResult Mensual(PagosMensualesVM vm)
    {
        try
        {
            if (!vm.Año.HasValue || !vm.Mes.HasValue || vm.Mes < 1 || vm.Mes > 12)
            {
                ModelState.AddModelError(string.Empty, "Ingrese un valor valido");
                return View(vm);
            }

            var lista = _cuListarPagosMensuales.PagosMensuales(vm.Año.Value, vm.Mes.Value);
            vm.Resultado = lista;
            if (vm.Resultado.Count == 0)
            {
                vm.Mensaje = "No existen Pagos Para el mes/año proporcionados";

            }

            return View(vm);

        }
        catch (DatosInvalidosException e)
        {
            ViewBag.msg = "Los datos no son validos";
        }
        catch (Exception e)
        {
            ViewBag.msg = e.Message;


        }
        return View(vm);
    }


    public IActionResult UsuariosConPago()
    {
        return View(new UsuariosConPagoVM());
    }

    [HttpPost]

public IActionResult UsuariosConPago(UsuariosConPagoVM vm)
    {
        try
        {
            if (vm.Monto == null || vm.Monto == 0)
            {
                ModelState.AddModelError(string.Empty, "Ingrese un valor valido");

            }

            var lista = _cuObtenerUsauriosConPago.ObtenerUsuariosDadoValor(vm.Monto);
            vm.lista = lista;
            if (vm.lista.Count == 0)
            {
                vm.Mensaje = "No existen usuarios con pagos mayor a ese valor";

            }

            return View(vm);
        }
        catch (DatosInvalidosException e)
        {
            ViewBag.msg = "Los datos no son validos";
        }
        catch (Exception e)
        {
            ViewBag.msg = e.Message;


        }
        return View(vm);
    }
}