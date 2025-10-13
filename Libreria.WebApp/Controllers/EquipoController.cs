using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.DTOs.DTOs.RolDTO;
using Libreria.LogicaAplicacion.CasosUso.CUEquipo;
using Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;
using Libreria.WebApp.Filtros;
using Microsoft.AspNetCore.Mvc;
using Index = Microsoft.EntityFrameworkCore.Metadata.Internal.Index;

namespace Libreria.WebApp.Controllers;


public class EquipoController : Controller
{
    private ICUAltaEquipo _cuAltaEquipo;

    public EquipoController(ICUAltaEquipo cuAltaEquipo)
    {
        _cuAltaEquipo = cuAltaEquipo;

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
    public IActionResult Create(DTOAltaEquipo  nuevo)
    {
        try
        {
            _cuAltaEquipo.AltaEquipo(nuevo);
            ViewBag.message = "Alta correctamente";

        }
        catch (Exception e)
        {
            ViewBag.message = e.Message;
            throw;
        }

        return View();
    }


}