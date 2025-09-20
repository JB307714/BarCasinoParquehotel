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
        void Add(TipoGasto nuevo);
        void Remove(TipoGasto tipoGasto);
        void Update(TipoGasto tipoGasto);
        List<TipoGasto> FindAll();
    }
}
