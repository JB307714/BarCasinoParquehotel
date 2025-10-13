using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;

public interface ICUAltaEquipo
{
    public void AltaEquipo(DTOAltaEquipo equipo);
}