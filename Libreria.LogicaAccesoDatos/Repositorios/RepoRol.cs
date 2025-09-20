using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoRol : IRepoRol
    {
        private AplicationDBContext _context;
        public RepoRol(AplicationDBContext context)
        {
            _context = context;
        }

        public void Add(Rol nuevo)
        {
            _context.Roles.Add(nuevo);
            _context.SaveChanges();
        }

        public void Remove(Rol rol)
        {
            _context.Roles.Remove(rol);
            _context.SaveChanges();
        }
    }
}
