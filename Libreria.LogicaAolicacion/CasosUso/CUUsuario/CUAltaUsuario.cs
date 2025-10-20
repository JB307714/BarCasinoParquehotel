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
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.CustomExceptions.CEUusario;

namespace Libreria.LogicaAplicacion.CasosUso.CUUsuario
{
    public class CUAltaUsuario : ICUAltaUsaurio
    {
        private IRepoUsuario _repoUsuario;
        private IRepoRol _repoRol;
        private IRepoAuditoria _repoAuditoria;
        private IRepoEquipo _repoEquipo;

        public CUAltaUsuario(IRepoUsuario repoUsuario
                            ,IRepoAuditoria repoAuditoria
                            ,IRepoRol repoRol
                            ,IRepoEquipo repoEquipo)
        {
            _repoUsuario = repoUsuario;
            _repoAuditoria = repoAuditoria;
            _repoRol = repoRol;
            _repoEquipo = repoEquipo;
        }
        

        public void AltaUsuario(DTOAltaUsuario nuevo)
        {
            try
            {
                if (nuevo.Apellido == null)
                {
                    throw new ApellidoVacioException("El Apellido no puede ser nulo");
                }

                if (nuevo.Nombre == null)
                {
                    throw new NombreVacioException("El Nombre no puede ser nulo");
                }


                Rol RoldelAutor = _repoRol.FindById(nuevo.idRol);
                Equipo EquipoUsuario = _repoEquipo.FindById(nuevo.IdEquipo);
                
                
                Usuario u = MapperUsuario.FromDTOAltaUsuarioTOUsuario(nuevo);
                u.rol = RoldelAutor;
                u.Equipo = EquipoUsuario;
                                                                                                 
                                                                                                 
                _repoUsuario.Add(u);
                Auditoria aud = new Auditoria();
                aud.Accion = "AltaUsuario Correcta";
                aud.Entidad = "Usuario";
                aud.EntidadId = u.Id;
                aud.Observaciones = JsonSerializer.Serialize(nuevo);
                _repoAuditoria.Add(aud);
                
                


                


            }
            catch (DatosInvalidosException e)
            {
                throw new DatosInvalidosException(e.Message);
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
