using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.Mappers;

public class MapperEquipo
{
    public static Equipo FromDTOAltaEquipoTOEquipo(DTOAltaEquipo dto)
    {
        Equipo equipo = new Equipo();
        equipo.Nombre = dto.Nombre;
        return equipo;
        
        
    }

    public static DTOEquipo FromEquipoToDTOEquipo(Equipo equipo)
    {
         DTOEquipo dto = new DTOEquipo();
         dto.Id = equipo.Id;
         dto.Nombre = equipo.Nombre;
         
        
        return dto;
    }

    public static List<DTOEquipo> FromListEquipoToListDTOEquipo(List<Equipo> equipos)
    {
        List<DTOEquipo> dtos = new List<DTOEquipo>();
        foreach (var Equipo in equipos)
        {
            dtos.Add(FromEquipoToDTOEquipo(Equipo));
        }
        return dtos;
    }
}