using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.LogicaNegocio.InterfacesRepositorios
{
    public interface IRepoPagoRegistrado
    {
        void Add(PagoRegistrado registro);
        
        List<PagoRegistrado> ObtenerTodosMes(int Año, int Mes);
        
  
        List<PagoRegistrado> ObtenerUsuariosConPagos(decimal valorPago);
        
        PagoRegistrado FindById(int id);
    }
}
