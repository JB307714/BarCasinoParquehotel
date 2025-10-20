using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoUsuario : IRepoUsuario
    {
        private AplicationDBContext _context;
        public RepoUsuario(AplicationDBContext context)
        {
            _context = context;
        }

        public void Add(Usuario nuevo) 
        {
            
            
                
            
                
            
           _context.Usuarios.Add(nuevo);
              _context.SaveChanges();
               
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
            return _context.Usuarios.Include(u => u.rol ).Include(u=>u.Equipo).Where(u =>u.Id==id).FirstOrDefault();
        }

        public List<Usuario> FindAll() 
        { 
            return _context.Usuarios.ToList();
        }

        public Usuario FindByEmail(string email)
        {
            return _context.Usuarios.Include(u=>u.rol).Include(u=>u.Equipo).Where(u=>u.Email.Equals(email)).SingleOrDefault();
        }
    }
}
