using Libreria.DTOs.DTOs.RolDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICURol;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.CustomExceptions.CEUusario;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CURol;

public class CUAltaRol: ICUAltaRol
{
    private IRepoRol _repoRol;
    private IRepoAuditoria _repoAuditoria;

    public CUAltaRol(IRepoRol repoRol, IRepoAuditoria repoAuditoria)
    {
        _repoRol = repoRol;
        _repoAuditoria = repoAuditoria;
        
    }
    public void AltaRol(DTOAltaRol nuevito)
    {
        try
        {
            if (nuevito.Nombre == null)
            {
                throw new NombreVacioException("El nombre no puede estar vacio");
            }
            else
            {
                Rol r = MapperRol.FromDTOAltaTipoGastoTOTipoGasto(nuevito);
                            int idInsertadoRol = _repoRol.Add(r);
                            Auditoria aud = new Auditoria();
                            aud.Entidad = "Rol";
                            aud.EntidadId = idInsertadoRol;
                
                            aud.Accion = "Alta Correcta";
                            aud.Observaciones = "Se ha guardado correctamente el rol.";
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
            aud.Entidad = "Rol";
            aud.EntidadId = null;
            aud.Observaciones = "Intento de alta de rol";
            aud.Accion = "Alta Incorrecta";
            aud.Observaciones = "Error de alta";
            _repoAuditoria.Add(aud);
            throw e;
        }
        
        
        
    }
}