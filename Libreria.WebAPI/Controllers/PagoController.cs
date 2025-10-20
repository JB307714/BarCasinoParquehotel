using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebAPI.Controllers;

[Route("api/[Controller]")]
[ApiController]
public class PagoController : Controller
{
    
    private ICUAltaPago _cuAltaPago;
    private ICUListarGastos _cuListarTipoGasto;
    private ICUObtenerMetodos _cuObtenerMetodos;
    private ICUListarPagosMensuales _cuListarPagosMensuales;
    private ICUObtenerUsauriosConPago _cuObtenerUsauriosConPago;
    private ICUObtenerPagoPorId _cuObtenerPagoPorId;

    public PagoController(ICUAltaPago cuAltaPago, ICUObtenerMetodos cuObtenerMetodos, ICUListarGastos cuListarTipoGasto,
        ICUListarPagosMensuales cuListarPagosMensuales,
        ICUObtenerUsauriosConPago cuObtenerUsuarios,
        ICUObtenerPagoPorId cuObtenerPagoPorId)
    {
        _cuAltaPago = cuAltaPago;

        _cuListarTipoGasto = cuListarTipoGasto;

        _cuObtenerMetodos = cuObtenerMetodos;

        _cuListarPagosMensuales = cuListarPagosMensuales;
        
        _cuObtenerUsauriosConPago = cuObtenerUsuarios;
        _cuObtenerPagoPorId = cuObtenerPagoPorId;
        
        



    }
   

    [HttpGet("{id}")]
    public IActionResult GetPago(int id)
    {
        try
        {
            DTOPagoRegistrado p = _cuObtenerPagoPorId.ObtenerPagoPorId(id);
            if (p == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(p);
            }

        }
        catch (Exception e)
        {
            return StatusCode(500);
            
        }
    }
}