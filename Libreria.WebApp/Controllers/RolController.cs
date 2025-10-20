using Libreria.DTOs.DTOs.RolDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.WebApp.Filtros;
using Microsoft.AspNetCore.Mvc;

namespace Libreria.WebApp.Controllers;

//[LogueadoAuthorize]
public class RolController : Controller
{
    private ICUAltaRol _cuAltaRol;

    public RolController(ICUAltaRol cuAltaRol)
    {
        _cuAltaRol = cuAltaRol;
        
    }
    
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(DTOAltaRol nuevo)
    {
        try
        {
            _cuAltaRol.AltaRol(nuevo);
            ViewBag.Message = "Rol creado con exito";

        }
        catch (DatosInvalidosException e)
        {
            ViewBag.msg = "Los datos no son validos";
        }
        catch (Exception e)
        {
            ViewBag.Message = "Error al crear el Rol: " + e.Message;
        }

        return View();
    }
    
}