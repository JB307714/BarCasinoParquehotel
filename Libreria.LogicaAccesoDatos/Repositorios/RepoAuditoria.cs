using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAccesoDatos.Repositorios;

public class RepoAuditoria :IRepoAuditoria
{
    private AplicationDBContext _context;
    public RepoAuditoria(AplicationDBContext context)
    {
        _context = context;
    }
    public int Add(Auditoria nueva)
    {
        _context.Auditorias.Add(nueva);
        _context.SaveChanges();
        return nueva.Id;
    }
}