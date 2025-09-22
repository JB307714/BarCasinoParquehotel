using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private ICUAltaUsaurio _CUAltaUsuario;

        public UsuarioController(ICUAltaUsaurio CUAltaUsuario)
        {
            _CUAltaUsuario = CUAltaUsuario;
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
        public IActionResult Create(DTOAltaUsuario nuevo)
        {
            try
            {
                _CUAltaUsuario.AltaUsuario(nuevo);
                ViewBag.Message = "Usuario creado con exito";

            }
            catch (Exception e)
            {
                ViewBag.Message = "Error al crear el Usuario: " + e.Message;
            }
            return View();
        }
    }
}
