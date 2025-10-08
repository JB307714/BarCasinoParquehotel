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
        Usuario buscado = _repoUsuario.FindByEmail(dto.Email);
        if (buscado != null)
        {
            if (Utilidades.Crypto.VerificarHashConBcrypt(dto.Password,buscado.Contrasena))
            {
                return MapperUsuario.FromUsuarioToDTOUsuario(buscado);
                
            }
        }
        return null;
    }
}