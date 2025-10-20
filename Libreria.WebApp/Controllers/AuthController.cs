using Libreria.DTOs.DTOs.DTOsLogin;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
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
            HttpContext.Session.SetString("LogueadoEmail", u.Email);
            HttpContext.Session.SetString("LogueadoRoles", u.Rol);
            HttpContext.Session.SetInt32("LogueadoIdUsuario", u.Id);

            ViewBag.msg = "Login Exitoso";
            return RedirectToAction("Index", "Home");


        }
        catch(DatosInvalidosException e)
        {
            ViewBag.msg= "Los datos no se encuentra registrado";
        }
        catch (Exception e)
        {
            ViewBag.msg = "No se pudo verificar el usuario";
        }
       return View();
    }
    
    public IActionResult Logout() {

        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
}