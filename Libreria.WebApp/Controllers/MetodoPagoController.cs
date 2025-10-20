using Libreria.DTOs.DTOs.MetodoPagoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.WebApp.Filtros;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers;


[LogueadoAuthorize]
public class MetodoPagoController : Controller
{
    private ICUAltaMetodoPago  _CUMetodoPago;

    public MetodoPagoController(ICUAltaMetodoPago  CUMetodoPago)
    {
        _CUMetodoPago = CUMetodoPago;
        
    }
    // GET
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(DTOAltaMetodoPago dto)
    {
        try
        {
            _CUMetodoPago.AltaMetodoPago(dto);
            ViewBag.message="Alta metodo pago";

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
        return View();
    }
}