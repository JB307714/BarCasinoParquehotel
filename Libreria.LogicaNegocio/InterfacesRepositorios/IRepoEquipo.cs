using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoEquipo
    {
        void Add(Equipo nuevo);
        void Remove(Equipo equipo);
        void Update(Equipo equipo);
        Equipo FindById(int id);
        List<Equipo> FindAll();
    }
}
