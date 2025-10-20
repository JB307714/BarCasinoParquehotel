using Libreria.DTOs.DTOs.PagoRegistadoDTO;

namespace Libreria.WebApp.Models;

public class UsuariosConPagoVM
{
    public decimal Monto { get; set; }
    public List<DTOPagoRegistrado> lista { get; set; }= new List<DTOPagoRegistrado>();
    public string Mensaje { get; set; }
}