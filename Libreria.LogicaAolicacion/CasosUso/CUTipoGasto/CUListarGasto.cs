using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto;

public class CUListarGasto : ICUListarGastos
{
    private IRepoTipoGasto _repoTipoGasto;

    public CUListarGasto(IRepoTipoGasto repoTipoGasto)
    {
        _repoTipoGasto = repoTipoGasto;
        
    }
    
    public List<DTOTipoGasto> TipoGastos()
    {
        List<TipoGasto> gastos = _repoTipoGasto.FindAll();
        List<DTOTipoGasto> gastosDTO = MapperTipoGasto.FromListTipoGastoToListDTOTipoGasto(gastos);
        return gastosDTO;
        
    }
}