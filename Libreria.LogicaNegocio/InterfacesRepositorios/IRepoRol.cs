using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoRol
    {
        int Add(Rol nuevo);
        void Remove(Rol rol);
        void Update(Rol rol);
        List<Rol> FindAll();
        Rol FindById(int id);
        
    }
}
