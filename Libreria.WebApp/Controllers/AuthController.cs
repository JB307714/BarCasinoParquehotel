using Libreria.DTOs.DTOs.DTOsLogin;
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
            _cuLogin.VerificarExistencia(dtoLogin);
            ViewBag.msg = "Login Exitoso";


        }
        catch (Exception e)
        {
            ViewBag.msg = "No se pudo verificar el usuario";
        }
       return View();
    }
}