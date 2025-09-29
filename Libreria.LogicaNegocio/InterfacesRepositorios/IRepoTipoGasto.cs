using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoTipoGasto
    {
        int Add(TipoGasto nuevo);
        void Remove(int id);
        void Update(TipoGasto tipoGasto);
        List<TipoGasto> FindAll();
        
        TipoGasto FindByID(int id);
    }
}
