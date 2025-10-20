using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Libreria.LogicaAccesoDatos.Repositorios
{
    public class RepoPagoRegistrado : IRepoPagoRegistrado
    {
        private AplicationDBContext _context;
        public RepoPagoRegistrado(AplicationDBContext context)
        {
            _context = context;
        }

        public void Add(PagoRegistrado registro)
        {
            _context.PagosRegistrados.Add(registro);
            _context.SaveChanges();
        }

        public List<PagoRegistrado> ObtenerTodosMes(int anio, int mes)
        {
            var listaFinal = new List<PagoRegistrado>();

            // --- PAGOS ÚNICOS ---
            var pagosUnicos = _context.PagosRegistrados
                .OfType<PagoUnico>()
                .Include(p => p.Usuario)
                .Include(p => p.TipoGasto)
                .Include(p => p.MetodoPagos)
                .Where(p => p.FechaPago.Year == anio && p.FechaPago.Month == mes)
                .ToList();

            foreach (var pago in pagosUnicos)
            {
                listaFinal.Add(pago);
            }

            // --- PAGOS RECURRENTES ---
            var pagosRecurrentes = _context.PagosRegistrados
                .OfType<PagoRecurrente>()
                .Include(p => p.Usuario)
                .Include(p => p.TipoGasto)
                .Include(p => p.MetodoPagos)
                .Where(pr =>
                    (pr.FechaInicio.Year < anio || (pr.FechaInicio.Year == anio && pr.FechaInicio.Month <= mes)) &&
                    (pr.FechaFin.Year > anio || (pr.FechaFin.Year == anio && pr.FechaFin.Month >= mes)))
                .ToList();

            foreach (var pago in pagosRecurrentes)
            {
                listaFinal.Add(pago);
            }

            return listaFinal;
        }

        public List<PagoRegistrado> ObtenerUsuariosConPagos(decimal valorPago)
        {
            var listaFinal = new List<PagoRegistrado>();
            
            var PagosUsuarios=_context.PagosRegistrados.OfType<PagoRegistrado>().
                Include(p => p.Usuario).
                Include(p => p.TipoGasto).
                Include(p => p.MetodoPagos).
                Where(p=>p.Monto >= valorPago)
                .ToList();
            foreach (var p in PagosUsuarios)
            {
                
                listaFinal.Add(p);
            }
           
            return listaFinal;
            
        }

        public PagoRegistrado FindById(int id)
        {
            return _context.PagosRegistrados.Include(x=>x.MetodoPagos).Include(x=>x.TipoGasto).Where(x => x.Id == id).FirstOrDefault();
        }
    }
}
