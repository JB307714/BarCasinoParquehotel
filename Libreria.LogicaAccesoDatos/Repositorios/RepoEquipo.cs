using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoEquipo : IRepoEquipo
    {
        private AplicationDBContext _context;
        public RepoEquipo(AplicationDBContext context)
        {
            _context = context;
        }

        //EJEMPLO DE USO DE REPO ESTO ES PARA TODOS LOS REPOS ...
        public void Add(Equipo nuevo)
        {
            _context.Equipos.Add(nuevo);
            _context.SaveChanges();
        }

        public void Remove(Equipo equipo)
        {
            _context.Equipos.Remove(equipo);
            _context.SaveChanges();
        }

        public void Update(Equipo equipo)
        {
            _context.Equipos.Update(equipo);
            _context.SaveChanges();
        }

        public Equipo FindById(int id)
        {
            return _context.Equipos.FirstOrDefault(e => e.Id == id);
        }

        public List<Equipo> FindAll()
        {
            return _context.Equipos.ToList();
        }

       

        

    }
}
