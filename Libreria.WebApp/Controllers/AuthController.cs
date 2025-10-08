using Libreria.DTOs.DTOs.DTOsLogin;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers;

public class AuthController : Controller
{
    private ICULogin _cuLogin;

    public AuthController(ICULogin cuLogin)
    {
        _cuLogin = cuLogin;
    }
    // GET
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Login(DTOLogin dtoLogin)
    {
        try
        {
            // Verifico existencia de usuario
            DTOUsuario u = _cuLogin.VerificarExistencia(dtoLogin);
            
            //Grabar las variables de sesion.
            HttpContext.Session.SetInt32("Usuario", u.Id);
            HttpContext.Session.SetString("Rol", u.Rol );
            ViewBag.msg = "Login Exitoso";


        }
        catch (Exception e)
        {
            ViewBag.msg = "No se pudo verificar el usuario";
        }
       return View();
    }
}