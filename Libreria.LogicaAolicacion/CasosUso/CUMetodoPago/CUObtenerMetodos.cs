using Libreria.DTOs.DTOs.MetodoPagoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUMetodoPago;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUMetodoPago;

public class CUObtenerMetodos: ICUObtenerMetodos
{
    private IRepoMetodoPago _repoMetodo;

    public CUObtenerMetodos(IRepoMetodoPago repo)
    {
        _repoMetodo = repo;
        
    }
    
    public List<DTOMetodoPago> ObtenerMetodoPagos()
    {
        List<MetodoPago> metodos = _repoMetodo.FindAll();
        List<DTOMetodoPago> MetodosDTO = MapperMetodoPago.FromListMetodoPagoToListDTOMetodoPago(metodos);
        return MetodosDTO;
    }
}