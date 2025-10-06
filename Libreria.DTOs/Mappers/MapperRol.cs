using Libreria.DTOs.DTOs.RolDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.Mappers;

public class MapperRol
{
    public static Rol FromDTOAltaTipoGastoTOTipoGasto(DTOAltaRol dto)
    {
        Rol rol = new Rol();
        rol.Nombre = dto.Nombre;
         return rol; 
    }
    
    public static DTORol FromUsuarioToDTOUsuario(Rol rol)
    {
        DTORol dto = new DTORol();
        dto.Id = rol.Id;
        dto.Nombre = rol.Nombre;
        
            
        return dto;
    }
    
    public static List<DTORol> FromListRolToListDTORol(List<Rol> roles)
    {
        List<DTORol> dtos = new List<DTORol>();
        foreach (var rols in roles)
        {
            dtos.Add(FromUsuarioToDTOUsuario(rols));
        }
        return dtos;
    }
}

