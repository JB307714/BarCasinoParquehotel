using Libreria.LogicaNegocio.Entidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAccesoDatos
{
    public class AplicationDBContext : DbContext
    {
        public AplicationDBContext(DbContextOptions<AplicationDBContext>options) : base (options) 
        {
            
        }



        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<TipoGasto> TipoGastos { get; set; }
        public DbSet<PagoRegistrado> PagosRegistrados { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Equipo> Equipos { get; set; }
        public DbSet<PagoRecurrente> PagosRecurrentes { get; set; }
        public DbSet<MetodoPago> MetodoPagos    { get; set; }
        public DbSet<PagoUnico> PagosUnicos { get; set; }
        public DbSet<Auditoria> Auditorias { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }

    }
}
