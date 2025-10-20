using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.Mappers;

public class MapperPagoRegistrado
{
    public static PagoRegistrado FromDTOAltaPagoTOPagoRegistrado(DTOAltaPago dtoAltaPago)
    {
        if (dtoAltaPago.TipoPago == "Unico")
        {
            PagoUnico pagoUnico = new PagoUnico();
            
            pagoUnico.descripcion = dtoAltaPago.descripcion;
            pagoUnico.Monto = dtoAltaPago.Monto;
            pagoUnico.IdUsuario = dtoAltaPago.IdUsuario;
            pagoUnico.IdTipoPago = dtoAltaPago.IdTipoGasto;
            pagoUnico.IdMetodoPago = dtoAltaPago.IdMetodoPago;
            
            
            pagoUnico.FechaPago = dtoAltaPago.FechaPago;
            pagoUnico.NroRecibo = dtoAltaPago.NroRecibo;
            return pagoUnico;
            
        }else
        {
            PagoRecurrente pagoRecurrente = new PagoRecurrente();
            
            pagoRecurrente.descripcion = dtoAltaPago.descripcion;
            pagoRecurrente.Monto = dtoAltaPago.Monto;
            pagoRecurrente.IdUsuario = dtoAltaPago.IdUsuario;
            pagoRecurrente.IdTipoPago = dtoAltaPago.IdTipoGasto;
            pagoRecurrente.IdMetodoPago = dtoAltaPago.IdMetodoPago;
            
            
            pagoRecurrente.FechaInicio = dtoAltaPago.FechaInicio;
            pagoRecurrente.FechaFin = dtoAltaPago.FechaFin;
            pagoRecurrente.ProximoPago = dtoAltaPago.ProximoPago;
            return pagoRecurrente;
        } 
            
            
            
    }

    public static DTOPagoRegistrado FromPagoRegistradoTODtoPagoRegistrado(PagoRegistrado pagoRegistrado)
    {
        DTOPagoRegistrado dto = new DTOPagoRegistrado();
        dto.Id = pagoRegistrado.Id;
        dto.MetodoPago = pagoRegistrado.MetodoPagos?.Nombre;
        
        dto.descripcion = pagoRegistrado.descripcion;
        dto.Monto = pagoRegistrado.Monto;
        dto.Usuario = pagoRegistrado.IdUsuario.ToString();
        dto.TipoGasto = pagoRegistrado.TipoGasto?.Nombre;
        
        
        return dto;

    }

    public static List<DTOPagoRegistrado> FromListPagoRegistradoTOPago(List<PagoRegistrado> pago)
    {
        List<DTOPagoRegistrado> lista = new List<DTOPagoRegistrado>();
        foreach (PagoRegistrado p in pago)
        {
            lista.Add(FromPagoRegistradoTODtoPagoRegistrado(p));
            
        }
        return lista;
    }
}


    
