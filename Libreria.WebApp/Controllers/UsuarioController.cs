using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.WebApp.Filtros;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers
{
   
    //[LogueadoAuthorize("Gerente")]
    public class UsuarioController : Controller
    {
        private ICUAltaUsaurio _CUAltaUsuario;
        private ICUListarUsuarios _CUListarUsuarios;
        private ICUObtenerRoles  _CUObtenerRoles;
        private ICUObtenerEquipos   _CUObtenerEquipos;

        public UsuarioController(ICUAltaUsaurio CUAltaUsuario, ICUListarUsuarios CUListarUsuarios, ICUObtenerRoles CUObtenerRoles, ICUObtenerEquipos CUObtenerEquipos)
        {
            _CUAltaUsuario = CUAltaUsuario;
            _CUListarUsuarios = CUListarUsuarios;
            _CUObtenerRoles = CUObtenerRoles;
            _CUObtenerEquipos = CUObtenerEquipos;
        }

        
        public IActionResult Index()
        {
            return View(_CUListarUsuarios.Usuarios());
        }

        public IActionResult Create()
        {
            var dto = new DTOAltaUsuario();
            dto.Rol = _CUObtenerRoles.ObtenerRoles();
            dto.Equipos = _CUObtenerEquipos.ObtenerEquipos();
            return View(dto);
            
            
            
        }

        [HttpPost]
        public IActionResult Create(DTOAltaUsuario nuevo)
        {
            try
            {
                _CUAltaUsuario.AltaUsuario(nuevo);
                
                ViewBag.Message = "Usuario creado con exito"+ $"{nuevo.Email} ";

            }
            catch (Exception e)
            {
                ViewBag.Message = "Error al crear el Usuario: " + e.Message;
            }
            DTOAltaUsuario dto = new DTOAltaUsuario();
            dto.Rol = _CUObtenerRoles.ObtenerRoles();
            dto.Equipos = _CUObtenerEquipos.ObtenerEquipos();
            return View(dto);
        }
    }
}
