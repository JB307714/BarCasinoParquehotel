using Libreria.DTOs.DTOs.PagoRegistadoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUPagoRegistrado;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUPagoRegistrado;

public class CUListarPagosMensuales : ICUListarPagosMensuales
{
    private IRepoAuditoria _repoAuditoria;
    private IRepoPagoRegistrado _repoPagoRegistrado;

    public CUListarPagosMensuales(IRepoAuditoria repoAuditoria, IRepoPagoRegistrado repoPagoRegistrado)
    {
        _repoAuditoria = repoAuditoria;
        _repoPagoRegistrado = repoPagoRegistrado;
        
    }
    
    public List<DTOPagoRegistrado> PagosMensuales(int Año, int Mes)
    {
        var pagos = _repoPagoRegistrado.ObtenerTodosMes(Año, Mes).ToList();
        
        var lista = new List<DTOPagoRegistrado>();

        int MesesRestantes(DateTime FechaFin)
        {
            var diferencia = (FechaFin.Year - Año) * 12 + (FechaFin.Month - Mes);
            return Math.Max(0, diferencia);
        }

        foreach (var p in pagos)
        {
            var dto = MapperPagoRegistrado.FromPagoRegistradoTODtoPagoRegistrado(p);

            if (p is PagoRecurrente pr)
            {
                dto.SaldoPendiente = MesesRestantes(pr.FechaFin) * p.Monto;
            }
            else
            {
                dto.SaldoPendiente = 0;
            }
            lista.Add(dto);
        }
        return lista;
        
    }
}