using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.CustomExceptions.CEPagoRegistrado;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;

public class CUAltaPago : ICUAltaPago
{
    private IRepoMetodoPago  _repoMetodoPago;
    private IRepoTipoGasto  _repoTipoGasto;
    private IRepoPagoRegistrado _repoPagoRegistrado;
    private IRepoAuditoria _repoAuditoria;

    public CUAltaPago(IRepoMetodoPago repoMetodoPago, IRepoPagoRegistrado repoPagoRegistrado, IRepoTipoGasto repoTipoGasto, IRepoAuditoria repoAuditoria)
    {
        _repoMetodoPago = repoMetodoPago;
        _repoPagoRegistrado = repoPagoRegistrado;
        _repoTipoGasto = repoTipoGasto;
        _repoAuditoria = repoAuditoria;
        
    }
    
    public void AltaPago(DTOAltaPago pago)
    {


        try
        {
            if (pago.Monto == 0)
            {
                throw new MontoInvalidoException("El Monto no puede ser 0");
            }

            if (pago.FechaPago == null)
            {
                throw new FechaInvalidaException("El Fecha no puede ser nula");
            }
            
            MetodoPago Metodo = _repoMetodoPago.FindById(pago.IdMetodoPago);
            TipoGasto Tipo = _repoTipoGasto.FindByID(pago.IdTipoGasto);


            PagoRegistrado p = MapperPagoRegistrado.FromDTOAltaPagoTOPagoRegistrado(pago);
            p.MetodoPagos = Metodo;
            p.TipoGasto = Tipo;
            _repoPagoRegistrado.Add(p);
            
            Auditoria aud = new Auditoria();
            aud.Entidad = "Pago";
            aud.EntidadId = null;
            aud.Observaciones = "Alta de Pago";
            aud.Accion = "Alta Correcta";
            aud.Observaciones = "Alta de Pago correcta y procesada";
            _repoAuditoria.Add(aud);

        }
        catch (DatosInvalidosException e)
        {
            throw new DatosInvalidosException(e.Message);
        }
        catch (Exception e)
        {
            Auditoria aud = new Auditoria();
            aud.Entidad = "Pago";
            aud.EntidadId = null;
            aud.Observaciones = "Intento de alta de Pago";
            aud.Accion = "Alta Incorrecta";
            aud.Observaciones = "Error de alta";
            _repoAuditoria.Add(aud);
            throw e;
        }


    }
}