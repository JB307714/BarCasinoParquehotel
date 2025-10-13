using Libreria.DTOs.DTOs.MetodoPagoDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;

public interface ICUObtenerMetodos
{
    public List<DTOMetodoPago>  ObtenerMetodoPagos();
    
}