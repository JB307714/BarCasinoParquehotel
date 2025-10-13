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
            pagoUnico.MetodoPagos = dtoAltaPago.MetodoPago;
            pagoUnico.descripcion = dtoAltaPago.descripcion;
            pagoUnico.Monto = dtoAltaPago.Monto;
            pagoUnico.IdUsuario = dtoAltaPago.IdUsuario;
            pagoUnico.TipoGasto = dtoAltaPago.TipoGastos;
            pagoUnico.FechaPago = dtoAltaPago.FechaPago;
            pagoUnico.NroRecibo = dtoAltaPago.NroRecibo;
            return pagoUnico;
            
        }else
        {
            PagoRecurrente pagoRecurrente = new PagoRecurrente();
            pagoRecurrente.MetodoPagos = dtoAltaPago.MetodoPago;
            pagoRecurrente.descripcion = dtoAltaPago.descripcion;
            pagoRecurrente.Monto = dtoAltaPago.Monto;
            pagoRecurrente.IdUsuario = dtoAltaPago.IdUsuario;
            pagoRecurrente.TipoGasto = dtoAltaPago.TipoGastos;
            pagoRecurrente.FechaInicio = dtoAltaPago.FechaInicio;
            pagoRecurrente.FechaFin = dtoAltaPago.FechaFin;
            pagoRecurrente.ProximoPago = dtoAltaPago.ProximoPago;
            return pagoRecurrente;
        } 
            
            
            
    }

    public static DTOPagoRegistrado FromPagoRecurrenteTODtoPagoRecurrente(PagoRegistrado pagoRegistrado)
    {
        DTOPagoRegistrado dto = new DTOPagoRegistrado();
        dto.Id = pagoRegistrado.Id;
        dto.MetodoPago = pagoRegistrado.MetodoPagos.ToString();
        dto.descripcion = pagoRegistrado.descripcion;
        dto.Monto = pagoRegistrado.Monto;
        dto.Usuario = pagoRegistrado.IdUsuario.ToString();
        dto.TipoGasto = pagoRegistrado.TipoGasto.ToString();
        
        return dto;

    }

    public static List<DTOPagoRegistrado> FromListPagoRegistradoTOPago(List<PagoRegistrado> pago)
    {
        List<DTOPagoRegistrado> lista = new List<DTOPagoRegistrado>();
        foreach (PagoRegistrado p in pago)
        {
            lista.Add(FromPagoRecurrenteTODtoPagoRecurrente(p));
            
        }
        return lista;
    }
}


    
