using Libreria.DTOs.DTOs.DTOsLogin;
using Libreria.DTOs.DTOs.UsuarioDTO;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUUsuario;

public interface ICULogin
{
    public DTOUsuario VerificarExistencia(DTOLogin dto);

}