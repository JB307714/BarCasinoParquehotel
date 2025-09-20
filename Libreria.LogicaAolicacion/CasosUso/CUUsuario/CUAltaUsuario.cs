using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAplicacion.CasosUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsaurio
    {
        private IRepoUsuario _repoUsuario;

        public CUAltaUsuario(IRepoUsuario repoUsuario)
        {
            _repoUsuario = repoUsuario;
        }
        

        public void AltaUsuario(DTOAltaUsuario nuevo)
        {
            Usuario u = MapperUsuario.FromDTOAltaUsuarioTOUsuario(nuevo);
            _repoUsuario.Add(u);
        }
    }
}
