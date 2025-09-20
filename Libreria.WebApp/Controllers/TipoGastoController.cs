using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
    public class TipoGastoController : Controller
    {

        private ICUAltaTipoGasto _CUAltaTipoGasto;

        public TipoGastoController(ICUAltaTipoGasto CUAltaTipoGasto)
        {
            _CUAltaTipoGasto = CUAltaTipoGasto;
        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DTOAltaTipoGasto nuevo)
        {
            try{
                _CUAltaTipoGasto.AltaTipoGasto(nuevo);
                ViewBag.Message = "Tipo de gasto creado con exito";

            }
            catch (Exception e)
            {
                ViewBag.Message = "Error al crear el tipo de gasto: " + e.Message;
            }
            return View();
        }
    }
}
