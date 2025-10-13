using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUEquipo;

public class CUObtenerEquipos : ICUObtenerEquipos
{
    private IRepoEquipo _repoEquipo;

    public CUObtenerEquipos(IRepoEquipo repo)
    {
        _repoEquipo = repo;
        
    }
    public List<DTOEquipo> ObtenerEquipos()
    {
        List<Equipo> equipos = _repoEquipo.FindAll();
        List<DTOEquipo> EquiposDTO = MapperEquipo.FromListEquipoToListDTOEquipo(equipos);
        return EquiposDTO;
    }
}