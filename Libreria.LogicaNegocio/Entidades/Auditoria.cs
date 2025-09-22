using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaNegocio.Entidades
{
    public class Auditoria
    {
        public int Id { get; set; }
        public DateTime? FechaHora { get; set; }
        public string? Accion { get; set; }
        public string? Entidad { get; set; }
        public string? Usuario { get; set; }
        public int? EntidadId { get; set; }
        public string? Observaciones { get; set; }

        public Auditoria()
        {
            FechaHora = DateTime.Now;
        }
    }
}
