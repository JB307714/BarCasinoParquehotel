using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoRol
    {
        void Add(Entidades.Rol nuevo);
        void Remove(Entidades.Rol rol);
        // Consider adding other methods like Update, GetById, GetAll if needed
    }
}
