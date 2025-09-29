using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto;

public class CUObtenerTipoGasto : ICUObtenerTipoGasto
{
    
    private IRepoTipoGasto _repoTipoGasto;
    private IRepoAuditoria _repoAuditoria;

    public CUObtenerTipoGasto(IRepoTipoGasto repoTipoGasto, IRepoAuditoria repoAuditoria)
    {
        _repoTipoGasto = repoTipoGasto;
        _repoAuditoria = repoAuditoria;
        
    }
    public DTOTipoGasto ObtenerTipoGasto(int id)
    {
        try
        {
            TipoGasto buscado = _repoTipoGasto.FindByID(id);
            DTOTipoGasto ret = MapperTipoGasto.FromTipoGastoToDTOTipoGasto(buscado);
            
            return ret;

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}