using Libreria.DTOs.DTOs.PagoRegistadoDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;

public interface ICUListarPagosMensuales
{
    List<DTOPagoRegistrado> PagosMensuales(int Año, int Mes);

}