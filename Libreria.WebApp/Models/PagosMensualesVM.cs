using Libreria.DTOs.DTOs.PagoRegistadoDTO;

namespace Libreria.WebApp.Models;

public class PagosMensualesVM
{
    public int? Año { get; set; }
    public int? Mes { get; set; }
    
    public List<DTOPagoRegistrado> Resultado { get; set; } = new List<DTOPagoRegistrado>();
    
    public string? Mensaje  { get; set; }
}