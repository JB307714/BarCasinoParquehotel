using Libreria.DTOs.DTOs.UsuarioDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;

namespace Libreria.LogicaAplicacion.CasosUso.CUUsuario;

public class CUListarUsuarios : ICUListarUsuarios
{
    private IRepoUsuario _repoUsuario;

    public CUListarUsuarios(IRepoUsuario repoUsuario)
    {
        _repoUsuario = repoUsuario;
        
    }

    public List<DTOUsuario> Usuarios()
    {
        List<Usuario> usuarios = _repoUsuario.FindAll();
        List<DTOUsuario> UsuariosDTO = MapperUsuario.FromListUsuarioToListDTOUsuario(usuarios);
        return UsuariosDTO;

    }

}