using System.Data;
using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.CustomExceptions.CEPagoRegistrado;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;

public class CUObtenerPagoPorId : ICUObtenerPagoPorId
{
    private IRepoAuditoria _repoAuditoria;
    private IRepoPagoRegistrado _repoPagoRegistrado;
    private IRepoUsuario _repoUsuario;
    private IRepoMetodoPago _repoMetodoPago;
    private IRepoTipoGasto _repoTipoGasto;

    public CUObtenerPagoPorId(IRepoAuditoria repoAuditoria, IRepoPagoRegistrado repoPagoRegistrado, IRepoUsuario repoUsuario,  IRepoMetodoPago repoMetodoPago, IRepoTipoGasto repoTipoGasto)
    {
        _repoAuditoria = repoAuditoria;
        _repoPagoRegistrado = repoPagoRegistrado;
        _repoUsuario = repoUsuario;
        _repoMetodoPago = repoMetodoPago;
        _repoTipoGasto = repoTipoGasto;
        
        
        
    }
    public DTOPagoRegistrado ObtenerPagoPorId(int id)
    {
        
        
       
        
        
            PagoRegistrado buscado = _repoPagoRegistrado.FindById(id);
            if (buscado == null)
            {
                throw new PagoNoEncontradoExcetion("El registro no existe");
            }
            
            
                DTOPagoRegistrado ret = MapperPagoRegistrado.FromPagoRegistradoTODtoPagoRegistrado(buscado);
            
            
            
            return ret;

        
        

        
    }
}