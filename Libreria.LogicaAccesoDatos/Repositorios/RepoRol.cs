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


        public int Add(Rol nuevo)
        {
            _context.Roles.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        public void Remove(Rol rol)
        {
            _context.Roles.Remove(rol);
            _context.SaveChanges();
            
        }

        public void Update(Rol rol)
        {
            _context.Roles.Update(rol);
            _context.SaveChanges();
        }

        public List<Rol> FindAll()
        {
            return _context.Roles.ToList();
        }

        public Rol FindById(int id)
        {
            return _context.Roles.FirstOrDefault(r => r.Id == id);
        }
    }
}
