using System.Text.Json;
using Libreria.DTOs.DTOs.MetodoPagoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUMetodoPago;

public class CUAltaMetodoPago : ICUAltaMetodoPago
{
    private IRepoMetodoPago  _repoMetodoPago;
    private IRepoAuditoria _repoAuditoria;

    public CUAltaMetodoPago(IRepoAuditoria repoAuditoria, IRepoMetodoPago  repoMetodoPago)
    {
        _repoAuditoria = repoAuditoria;
        _repoMetodoPago = repoMetodoPago;
        
    }
    public void AltaMetodoPago(DTOAltaMetodoPago dto)
    {
        try
        {
            MetodoPago m = MapperMetodoPago.FromDTOAltaMetodoPagoTOMetodoPago(dto);
            _repoMetodoPago.Add(m);
            Auditoria aud = new Auditoria();
            aud.Entidad = "MetodoPago";
            aud.EntidadId = m.Id;
                
            aud.Accion = "Alta Correcta";
            aud.Observaciones = JsonSerializer.Serialize(m);
            _repoAuditoria.Add(aud);
            

        }
        catch (Exception e)
        {
            Auditoria aud = new Auditoria();
            aud.Entidad = "MetodoPago";
            aud.EntidadId = null;
            aud.Observaciones = "Nuevo MetodoPago";
            aud.Accion = "Alta Incorrecta";
            aud.Observaciones = "Error de alta";
            _repoAuditoria.Add(aud);
            throw;
        }
        
    }
}