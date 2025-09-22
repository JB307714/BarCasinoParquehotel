using Libreria.DTOs.DTOs.DTOsLogin;
using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUUsuario;

public class CULogin:ICULogin
{
    private IRepoUsuario  _repoUsuario;

    public CULogin(IRepoUsuario repoUsuario)
    {
        _repoUsuario = repoUsuario;
        
    }
    
    public DTOUsuario VerificarExistencia(DTOLogin dto)
    {
        Usuario buscado = _repoUsuario.FindByUsername(dto.Username);
        if (buscado is not null)
        {
            if (buscado.Contrasena == dto.Password)
            {
                return MapperUsuario.FromUsuarioToDTOUsuario(buscado);
            }
            
                
            
        }
        return null; //tengo que armar CUSTOM EXCEPTIONS
        
    }
}