using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.DTOs.Mappers
{
    public class MapperUsuario
    {
        public static Usuario FromDTOAltaUsuarioTOUsuario(DTOAltaUsuario dto)
        {
            Usuario usuario = new Usuario();
            usuario.Nombre= dto.Nombre;
            usuario.Apellido= dto.Apellido;
            usuario.Email = dto.Email;
            usuario.Contrasena = Utilidades.Crypto.HashConBcrypt(dto.Contrasena);
            
            return usuario;
        }

        public static Usuario FromDTOUsuarioTOUsuario(DTOUsuario dto)
        {
            Usuario usuario = new Usuario();
            usuario.Nombre = dto.Nombre;
            usuario.Apellido = dto.Apellido;
            usuario.Email = dto.Email;
            usuario.Contrasena = dto.Contrasena;
            
            
            return usuario;
        }

        public static DTOUsuario FromUsuarioToDTOUsuario(Usuario usuario)
        {
            DTOUsuario dto = new DTOUsuario();
            dto.Id = usuario.Id;
            dto.Nombre = usuario.Nombre;
            dto.Apellido = usuario.Apellido;
            dto.Email = usuario.Email;
            dto.Equipo = usuario.Equipo.ToString();
            dto.Rol = usuario.rol.ToString();
            dto.Contrasena = usuario.Contrasena;
            
            return dto;
        }

        public static List<DTOUsuario> FromListUsuarioToListDTOUsuario(List<Usuario> usuarios)
        {
            List<DTOUsuario> dtos = new List<DTOUsuario>();
            foreach (var usuario in usuarios)
            {
                dtos.Add(FromUsuarioToDTOUsuario(usuario));
            }
            return dtos;
        }

        
    }
}
