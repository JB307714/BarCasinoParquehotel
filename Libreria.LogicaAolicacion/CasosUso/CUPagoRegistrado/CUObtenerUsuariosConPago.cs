using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;

public class CUObtenerUsuariosConPago: ICUObtenerUsauriosConPago
{
    private IRepoAuditoria _repoAuditoria;
    private IRepoPagoRegistrado _repoPagoRegistrado;
    private IRepoUsuario _repoUsuario;
    private IRepoMetodoPago _repoMetodoPago;
    private IRepoTipoGasto _repoTipoGasto;

    public CUObtenerUsuariosConPago(IRepoAuditoria repoAuditoria, IRepoPagoRegistrado repoPagoRegistrado, IRepoUsuario repoUsuario,  IRepoMetodoPago repoMetodoPago, IRepoTipoGasto repoTipoGasto)
    {
        _repoAuditoria = repoAuditoria;
        _repoPagoRegistrado = repoPagoRegistrado;
        _repoUsuario = repoUsuario;
        _repoMetodoPago = repoMetodoPago;
        _repoTipoGasto = repoTipoGasto;
        
    }
    public List<DTOPagoRegistrado> ObtenerUsuariosDadoValor(decimal Valor)
    {
        var pagos = _repoPagoRegistrado.ObtenerUsuariosConPagos(Valor);
        var lista = new List<DTOPagoRegistrado>();

        foreach (var p in pagos)
        {
            var dto = new DTOPagoRegistrado();
            
             dto = MapperPagoRegistrado.FromPagoRegistradoTODtoPagoRegistrado(p);
            
            lista.Add(dto);
        }
        return lista;
    }
}