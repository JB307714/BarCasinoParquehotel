using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUUsuario
{
    public interface ICUAltaUsaurio
    {
        
        public void AltaUsuario(DTOAltaUsuario nuevo);
    }
}
