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
        private IRepoAuditoria _repoAuditoria;

        public CUAltaUsuario(IRepoUsuario repoUsuario
                            ,IRepoAuditoria repoAuditoria)
        {
            _repoUsuario = repoUsuario;
            _repoAuditoria = repoAuditoria;
        }
        

        public void AltaUsuario(DTOAltaUsuario nuevo)
        {
            try
            {
                Usuario u = MapperUsuario.FromDTOAltaUsuarioTOUsuario(nuevo);
                int idInsertado = _repoUsuario.Add(u);
                
                Auditoria aud = new Auditoria();
                aud.Accion = "AltaUsuario Correcta";
                aud.Entidad = "Usuario";
                aud.EntidadId  = idInsertado;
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
