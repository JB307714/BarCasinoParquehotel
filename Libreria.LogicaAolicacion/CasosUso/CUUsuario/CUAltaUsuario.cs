using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Libreria.LogicaAplicacion.CasosUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsaurio
    {
        private IRepoUsuario _repoUsuario;
        private IRepoRol _repoRol;
        private IRepoAuditoria _repoAuditoria;

        public CUAltaUsuario(IRepoUsuario repoUsuario
                            ,IRepoAuditoria repoAuditoria
                            ,IRepoRol repoRol)
        {
            _repoUsuario = repoUsuario;
            _repoAuditoria = repoAuditoria;
            _repoRol = repoRol;
        }
        

        public void AltaUsuario(DTOAltaUsuario nuevo)
        {
            try
            {
                Rol RoldelAutor = _repoRol.FindById(nuevo.idRol);
                
                
                Usuario u = MapperUsuario.FromDTOAltaUsuarioTOUsuario(nuevo);
                u.rol = RoldelAutor;
                _repoUsuario.Add(u);
                
                
                Auditoria aud = new Auditoria();
                aud.Accion = "AltaUsuario Correcta";
                aud.Entidad = "Usuario";
                aud.EntidadId  = u.Id;
                aud.Observaciones= JsonSerializer.Serialize(nuevo);
                _repoAuditoria.Add(aud);


            }
            catch (Exception e)
            {
                Auditoria aud = new Auditoria();
                aud.Accion = "AltaUsuario Incorrecta";
                aud.Entidad = "Usuario";
                aud.EntidadId = null;
                aud.Observaciones= "Error al alta";
                _repoAuditoria.Add(aud);
                throw e;
            }
        }
    }
}
