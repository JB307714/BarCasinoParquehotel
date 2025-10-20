using Libreria.DTOs.DTOs.MetodoPagoDTO;
using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.DTOs.PagoRegistadoDTO;

public class DTOAltaPago
{
    public string TipoPago { get; set; }
    public List<DTOMetodoPago> MetodoPago { get; set; }
    public int IdMetodoPago { get; set; }
    public string descripcion { get; set; }
    public decimal Monto { get; set; }
    public int IdUsuario { get; set; }
    public List<DTOTipoGasto>  TipoGastos { get; set; }
    public int IdTipoGasto { get; set; }
    
    //UNICAMENTE PARA PAGO UNICO 
    public DateTime FechaPago { get; set; }
    public string NroRecibo { get; set; }
    
    //UNICAMENTE PARA PAGO RECURRENTE 
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime ProximoPago { get; set; }
    
}