using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.DTOs.PagoRegistadoDTO;

public class DTOAltaPago
{
    public string TipoPago { get; set; }
    public MetodoPago MetodoPago { get; set; }
    public string descripcion { get; set; }
    public decimal Monto { get; set; }
    public int IdUsuario { get; set; }
    public TipoGasto  TipoGastos { get; set; }
    public int idTipoGasto { get; set; }
    
    //UNICAMENTE PARA PAGO UNICO 
    public DateTime FechaPago { get; set; }
    public string NroRecibo { get; set; }
    
    //UNICAMENTE PARA PAGO RECURRENTE 
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }
    public DateTime ProximoPago { get; set; }
    
}