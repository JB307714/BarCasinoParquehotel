using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto;

public class CUEditarTipoGasto : ICUEditarTipoGasto
{
    private IRepoTipoGasto _repoTipoGasto;
    private IRepoAuditoria _repoAuditoria;

    public CUEditarTipoGasto(IRepoTipoGasto repoTipoGasto
        , IRepoAuditoria repoAuditoria)
    {
        _repoTipoGasto = repoTipoGasto;
        _repoAuditoria = repoAuditoria;
    }
    public void EditarTipoGasto(DTOTipoGasto dto)
    {
        try
        {
            TipoGasto aActulizar = _repoTipoGasto.FindByID(dto.Id);
            if (aActulizar is not null)
            {
                aActulizar.Nombre = dto.Nombre;
                aActulizar.Descripcion = dto.Descripcion;
                aActulizar.Activo = dto.Activo;
                _repoTipoGasto.Update(aActulizar);

                Auditoria aud = new Auditoria();
                aud.Entidad = "TipoGasto";
                aud.EntidadId = dto.Id;
                aud.Accion = "Editada Correctamente";
                aud.Observaciones = "";
                _repoAuditoria.Add(aud);

            }
        }
        catch (DatosInvalidosException e)
        {
            throw new DatosInvalidosException(e.Message);


        }
        catch (Exception e)
        {
            Auditoria aud = new Auditoria();
            aud.Entidad = "Tipo Gasto";
            aud.EntidadId = null;
            aud.Observaciones = "Intento de edit de Tipo gasto";
            aud.Accion = "Edit Incorrectamente";
            aud.Observaciones = "Error de Edit";
            _repoAuditoria.Add(aud);
        }
            
            
            
                
            
           

        
    
    }
}