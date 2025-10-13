using Libreria.DTOs.DTOs.TipoGastoDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;

public interface ICUObtenerTipoGasto
{
    DTOTipoGasto ObtenerTipoGasto(int id);
    
    
}