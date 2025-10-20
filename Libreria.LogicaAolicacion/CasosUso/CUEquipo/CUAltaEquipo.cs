using System.Text.Json;
using Libreria.DTOs.DTOs.EquipoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUEquipo;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUEquipo;

public class CUAltaEquipo: ICUAltaEquipo
{
    private IRepoAuditoria _repoAuditoria;
    private IRepoEquipo _repoEquipo;

    public CUAltaEquipo(IRepoAuditoria repoAuditoria, IRepoEquipo repoEquipo)
    {
        _repoAuditoria = repoAuditoria;
        _repoEquipo = repoEquipo;
        
        
    }
    public void AltaEquipo(DTOAltaEquipo nuevo)
    {
        try
        {
            Equipo e = MapperEquipo.FromDTOAltaEquipoTOEquipo(nuevo);
            _repoEquipo.Add(e);
            Auditoria aud = new Auditoria();
            aud.Entidad = "Equipo";
            aud.EntidadId = e.Id;

            aud.Accion = "Alta Correcta";
            aud.Observaciones = JsonSerializer.Serialize(e);
            _repoAuditoria.Add(aud);


        }
        catch (DatosInvalidosException e)
        {
            throw new DatosInvalidosException();
        }
        catch (Exception e)
        {
            Auditoria aud = new Auditoria();
            aud.Entidad = "Equipo";
            aud.EntidadId = null;
            aud.Observaciones = "Nuevo equipo";
            aud.Accion = "Alta Incorrecta";
            aud.Observaciones = "Error de alta";
            _repoAuditoria.Add(aud);
            throw;
        }
        
    }
}