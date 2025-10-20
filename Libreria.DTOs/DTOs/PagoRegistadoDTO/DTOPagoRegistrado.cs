namespace Libreria.DTOs.DTOs.PagoRegistadoDTO;

public class DTOPagoRegistrado
{
    public int Id { get; set; }
    public string MetodoPago { get; set; }
    public string descripcion { get; set; }
    public decimal Monto { get; set; }
    
    public int IdUsuario { get; set; }
    public string Usuario { get; set; }
    public string TipoGasto { get; set; }
    
    public decimal SaldoPendiente { get; set; }
    
    
    
}