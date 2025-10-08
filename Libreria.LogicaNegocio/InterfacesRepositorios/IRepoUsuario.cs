using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoUsuario
    {
        void Add(Usuario nuevo);
        void Remove(Usuario usuario);
        void Update(Usuario usuario);
        Usuario FindById(int id);
        List<Usuario> FindAll();
        
        Usuario FindByEmail(string Email);
        
    }
}
