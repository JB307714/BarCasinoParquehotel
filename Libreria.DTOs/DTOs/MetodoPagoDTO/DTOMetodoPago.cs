using Libreria.DTOs.DTOs.PagoRegistadoDTO;

namespace Libreria.DTOs.DTOs.MetodoPagoDTO;

public class DTOMetodoPago
{
    public int Id { get; set; }
    public string Nombre { get; set; }

    public List<DTOPagoRegistrado> PagosRegistrados { get; set; }
}