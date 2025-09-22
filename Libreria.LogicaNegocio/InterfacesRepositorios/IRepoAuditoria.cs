using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaNegocio.InterfacesRepositorios;

public interface IRepoAuditoria
{
    int Add(Auditoria nueva);
    
}