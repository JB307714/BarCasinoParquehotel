using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoUsuario : IRepoUsuario
    {
        private AplicationDBContext _context;
        public RepoUsuario(AplicationDBContext context)
        {
            _context = context;
        }

        public int Add(Usuario nuevo) 
        { 
           _context.Usuarios.Add(nuevo);
              _context.SaveChanges();
              return nuevo.Id ;
        }

        public void Remove(Usuario usuario) 
        { 
            _context.Usuarios.Remove(usuario);
            _context.SaveChanges();
        }

        public void Update(Usuario usuario) 
        { 
            _context.Usuarios.Update(usuario);
            _context.SaveChanges();
        }
        public Usuario FindById(int id) 
        { 
            return _context.Usuarios.FirstOrDefault(u => u.Id == id);
        }

        public List<Usuario> FindAll() 
        { 
            return _context.Usuarios.ToList();
        }

        public Usuario FindByUsername(string username)
        {
            return _context.Usuarios.Where(p=>p.Nombre == username).SingleOrDefault();
        }
    }
}
