using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
    public class UsuarioController : Controller
    {
        private ICUAltaUsaurio _CUAltaUsuario;
        private ICUListarUsuarios _CUListarUsuarios;
        private ICUObtenerRoles  _CUObtenerRoles;

        public UsuarioController(ICUAltaUsaurio CUAltaUsuario, ICUListarUsuarios CUListarUsuarios, ICUObtenerRoles CUObtenerRoles)
        {
            _CUAltaUsuario = CUAltaUsuario;
            _CUListarUsuarios = CUListarUsuarios;
            _CUObtenerRoles = CUObtenerRoles;
        }

        public IActionResult Index()
        {
            return View(_CUListarUsuarios.Usuarios());
        }

        public IActionResult Create()
        {
            var dto = new DTOAltaUsuario();
            dto.Rol = _CUObtenerRoles.ObtenerRoles();
            return View(dto);
            
            
            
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
            DTOAltaUsuario dto = new DTOAltaUsuario();
            dto.Rol = _CUObtenerRoles.ObtenerRoles();
            return View(dto);
        }
    }
}
