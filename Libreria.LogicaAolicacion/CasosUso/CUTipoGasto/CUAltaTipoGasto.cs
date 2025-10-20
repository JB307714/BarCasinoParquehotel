using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.DTOs.Mappers;
using Libreria.LogicaAccesoDatos.Repositorios;
using Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto;
using Libreria.LogicaNegocio.Entidades;
using Libreria.LogicaNegocio.InterfacesRepositorios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;
using Libreria.LogicaNegocio.CustomExceptions.CETipoGasto;
using Libreria.LogicaNegocio.CustomExceptions.CEUusario;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto
{
    public class CUAltaTipoGasto : ICUAltaTipoGasto
    {
        private IRepoTipoGasto _repoTipoGasto;
        private IRepoAuditoria _repoAuditoria;

        public CUAltaTipoGasto(IRepoTipoGasto repoTipoGasto
        , IRepoAuditoria repoAuditoria)
        {
            _repoTipoGasto = repoTipoGasto;
            _repoAuditoria = repoAuditoria;
        }

        public void AltaTipoGasto(DTOAltaTipoGasto nuevito)
        {
            try
            {
                if (nuevito.Nombre == null)
                {
                    throw new NombreVacioException("El Nombre no puede ser nulo");
                }

                if (nuevito.Descripcion == null)
                {
                    throw new DescripcionVaciaExeption("La Descripcion no puede ser nula");

                }

                TipoGasto t = MapperTipoGasto.FromDTOAltaTipoGastoTOTipoGasto(nuevito);
                int idInsertadoGasto = _repoTipoGasto.Add(t);
                Auditoria aud = new Auditoria();
                aud.Entidad = "TipoGasto";
                aud.EntidadId = idInsertadoGasto;

                aud.Accion = "Alta Correcta";
                aud.Observaciones = JsonSerializer.Serialize(t);
                _repoAuditoria.Add(aud);

            }
            catch (DatosInvalidosException e)
            {
                throw new DatosInvalidosException(e.Message);
            }
            catch (Exception e)
            {
                Auditoria aud = new Auditoria();
                aud.Entidad = "TipoGasto";
                aud.EntidadId = null;
                aud.Observaciones = "Nuevo TipoGasto";
                aud.Accion = "Alta Incorrecta";
                aud.Observaciones = "Error de alta";
                _repoAuditoria.Add(aud);
                throw e;
            }
        }

    }
}
