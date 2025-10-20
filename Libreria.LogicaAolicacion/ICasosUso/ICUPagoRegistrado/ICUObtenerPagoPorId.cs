using Libreria.DTOs.DTOs.PagoRegistadoDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;

public interface ICUObtenerPagoPorId
{
    DTOPagoRegistrado ObtenerPagoPorId(int id);
    
}