using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoTipoGasto : IRepoTipoGasto
    {
        private AplicationDBContext _context;

        public RepoTipoGasto(AplicationDBContext context)
        {
            _context = context;
        }

        public int Add(TipoGasto nuevo)
        {
            _context.TipoGastos.Add(nuevo);
            _context.SaveChanges();
            return nuevo.Id;
        }

        

        public void Remove(int id)
        {
            TipoGasto aEliminar = FindByID(id);
            _context.TipoGastos.Remove(aEliminar);
            _context.SaveChanges();
        }

        public void Update(TipoGasto tipoGasto)
        {
            _context.TipoGastos.Update(tipoGasto);
            _context.SaveChanges();
        }

        public List<TipoGasto> FindAll()
        {
            return _context.TipoGastos.ToList();
        }

        public TipoGasto FindByID(int id)
        {
            return _context.TipoGastos.Find(id);

        }
    }
}
