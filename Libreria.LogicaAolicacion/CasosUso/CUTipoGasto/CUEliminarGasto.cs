using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.CustomExceptions.CETipoGasto;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto;

public class CUEliminarGasto : ICUEliminarGasto
{
    private IRepoTipoGasto _repoTipoGasto;
    private IRepoAuditoria _repoAuditoria;

    public CUEliminarGasto(IRepoTipoGasto repoTipoGasto
        , IRepoAuditoria repoAuditoria)
    {
        _repoTipoGasto = repoTipoGasto;
        _repoAuditoria = repoAuditoria;
    }
    public void EliminarGasto(int id)
    {
        TipoGasto tipoGasto = _repoTipoGasto.FindByID(id);

        if (tipoGasto.Activo == false)
        {
            _repoTipoGasto.Remove(id);
                            Auditoria aud = new Auditoria();
                            aud.Entidad = "TipoGasto";
                            aud.EntidadId = id;
                            aud.Accion = "ELiminada Correctamente";
                            aud.Observaciones = "";
                            _repoAuditoria.Add(aud);
        }
        else
        {
            throw new TipoDeGastoActivoException("El TipoGasto ya existe");
        }
        
            
        
        
        
        
    }
}