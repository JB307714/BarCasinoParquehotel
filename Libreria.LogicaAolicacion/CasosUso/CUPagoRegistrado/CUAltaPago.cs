using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;

public class CUAltaPago : ICUAltaPago
{
    private IRepoMetodoPago  _repoMetodoPago;
    private IRepoTipoGasto  _repoTipoGasto;
    private IRepoPagoRegistrado _repoPagoRegistrado;

    public CUAltaPago(IRepoMetodoPago repoMetodoPago, IRepoPagoRegistrado repoPagoRegistrado, IRepoTipoGasto repoTipoGasto)
    {
        _repoMetodoPago = repoMetodoPago;
        _repoPagoRegistrado = repoPagoRegistrado;
        _repoTipoGasto = repoTipoGasto;
        
    }
    
    public void AltaPago(DTOAltaPago pago)
    {
        

        try
        {
            MetodoPago Metodo = _repoMetodoPago.FindById(pago.IdMetodoPago);
            TipoGasto Tipo = _repoTipoGasto.FindByID(pago.idTipoGasto);

            PagoRegistrado p = MapperPagoRegistrado.FromDTOAltaPagoTOPagoRegistrado(pago);
            p.MetodoPagos = Metodo;
            p.TipoGasto= Tipo;
            _repoPagoRegistrado.Add(p);

        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }


    }
}