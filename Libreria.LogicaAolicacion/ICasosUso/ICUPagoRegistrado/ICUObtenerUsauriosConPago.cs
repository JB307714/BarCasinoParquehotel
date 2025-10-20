using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.DTOs.RolDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;

public interface ICUObtenerUsauriosConPago
{
    List<DTOPagoRegistrado> ObtenerUsuariosDadoValor(decimal Valor);
}