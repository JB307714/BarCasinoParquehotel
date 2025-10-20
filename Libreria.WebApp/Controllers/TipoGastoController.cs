using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.Entidades;
using Libreria.WebApp.Filtros;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
   
    [LogueadoAuthorize]

    public class TipoGastoController : Controller
    {

        private ICUAltaTipoGasto _CUAltaTipoGasto;
        private ICUListarGastos _CUListarGastos;
        private ICUObtenerTipoGasto _CUObtenerTipoGasto;
        private ICUEditarTipoGasto _CUEditarTipoGasto;
        private ICUEliminarGasto _CUEliminarGasto;
        public TipoGastoController(ICUAltaTipoGasto CUAltaTipoGasto, ICUListarGastos CUListarGastos, ICUObtenerTipoGasto CUObtenerTipoGasto, ICUEditarTipoGasto CUEditarTipoGasto, ICUEliminarGasto CUEliminarGasto)
        {
            _CUAltaTipoGasto = CUAltaTipoGasto;
            _CUListarGastos = CUListarGastos;
            _CUObtenerTipoGasto = CUObtenerTipoGasto;
            _CUEditarTipoGasto = CUEditarTipoGasto;
            _CUEliminarGasto = CUEliminarGasto;
           
        }
        
       
        public IActionResult Index()
        {
            return View(_CUListarGastos.TipoGastos());
        }

        
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(DTOAltaTipoGasto nuevo)
        {
            try
            {
                _CUAltaTipoGasto.AltaTipoGasto(nuevo);
                ViewBag.Message = "Tipo de gasto creado con exito";

            }
            catch (DatosInvalidosException e)
            {
                ViewBag.msg = "Los datos no son validos";
            }
            catch (Exception e)
            {
                ViewBag.Message = "Error al crear el tipo de gasto: " + e.Message;
            }

            return View();
        }

        
        public IActionResult Edit(int id)
        {
            DTOTipoGasto dto = _CUObtenerTipoGasto.ObtenerTipoGasto(id);
            HttpContext.Session.SetInt32("IdTipoGastoSeleccionado", id);
            return View(dto);
        }

        [HttpPost]
        public IActionResult Edit(DTOTipoGasto nuevo)
        {
            int? idp = HttpContext.Session.GetInt32("IdTipoGastoSeleccionado");
            nuevo.Id = (int)idp;

            try
            {
                _CUEditarTipoGasto.EditarTipoGasto(nuevo);
                return RedirectToAction("Index", "TipoGasto");

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            

        }
        
        

        
        public IActionResult Delete(int id)
        {
            DTOTipoGasto buscado = _CUObtenerTipoGasto.ObtenerTipoGasto(id);
            return View(buscado);
            
        }
        
        [HttpPost]
        public IActionResult Delete(DTOTipoGasto dto)
        {
            _CUEliminarGasto.EliminarGasto(dto.Id);
            return RedirectToAction("Index", "TipoGasto");
        }
        
    }
}
