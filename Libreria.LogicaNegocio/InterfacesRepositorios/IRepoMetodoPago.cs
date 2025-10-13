using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoMetodoPago
    {
        void Add(MetodoPago metodoPago);
        
        List<MetodoPago> FindAll();
        
        MetodoPago FindById(int id);
    }
}
