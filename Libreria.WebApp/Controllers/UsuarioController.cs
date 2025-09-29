using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private ICUAltaUsaurio _CUAltaUsuario;
        private ICUListarUsuarios _CUListarUsuarios;

        public UsuarioController(ICUAltaUsaurio CUAltaUsuario, ICUListarUsuarios CUListarUsuarios)
        {
            _CUAltaUsuario = CUAltaUsuario;
            _CUListarUsuarios = CUListarUsuarios;
        }

        public IActionResult Index()
        {
            return View(_CUListarUsuarios.Usuarios());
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
