using Libreria.DTOs.DTOs.RolDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CURol;

public class CUObtenerRoles : ICUObtenerRoles
{
    private IRepoRol _repoRol;
    

    public CUObtenerRoles(IRepoRol repoRol)
    {
        _repoRol = repoRol;
        
        
    }
    public List<DTORol> ObtenerRoles()
    {
        List<Rol> roles = _repoRol.FindAll();
        List<DTORol> RolesDTO = MapperRol.FromListRolToListDTORol(roles);
        return RolesDTO;
    }
}