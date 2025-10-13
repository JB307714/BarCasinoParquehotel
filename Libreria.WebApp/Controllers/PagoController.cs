using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers;

public class PagoController : Controller
{
    private ICUAltaPago  _cuAltaPago;
    private ICUListarGastos  _cuListarTipoGasto;
    private ICUObtenerMetodos  _cuObtenerMetodos;

    public PagoController(ICUAltaPago  cuAltaPago, ICUObtenerMetodos cuObtenerMetodos, ICUListarGastos  cuListarTipoGasto)
    {
        _cuAltaPago = cuAltaPago;
        
        _cuListarTipoGasto  = cuListarTipoGasto;
        
        _cuObtenerMetodos = cuObtenerMetodos;
        
        
        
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
            var idUsuario = HttpContext.Session.GetInt32("IdUsuario");
            if (idUsuario == null)
            {
                // Redirigir si no está logueado
                return RedirectToAction("Login", "Auth");
            }
            dto.IdUsuario = (int)idUsuario;
            _cuAltaPago.AltaPago(dto);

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
}