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
using System.Threading.Tasks;

namespace Libreria.LogicaAplicacion.CasosUso.CUTipoGasto
{
    public class CUAltaTipoGasto : ICUAltaTipoGasto
    {
        private IRepoTipoGasto _repoTipoGasto;


        public CUAltaTipoGasto(IRepoTipoGasto repoTipoGasto)
        {
            _repoTipoGasto = repoTipoGasto;
        }

        public void AltaTipoGasto(DTOAltaTipoGasto nuevito)
        {
            TipoGasto t = MapperTipoGasto.FromDTOAltaTipoGastoTOTipoGasto(nuevito);
            _repoTipoGasto.Add(t);
        }

    }
}
