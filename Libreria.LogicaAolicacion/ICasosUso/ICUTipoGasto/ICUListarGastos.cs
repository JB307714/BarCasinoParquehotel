using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;

public interface ICUListarGastos
{
    List<DTOTipoGasto> TipoGastos();



}