using Libreria.DTOs.DTOs.TipoGastoDTO;
using Libreria.LogicaNegocio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.DTOs.Mappers
{
    public class MapperTipoGasto
    {
        public static TipoGasto FromDTOAltaTipoGastoTOTipoGasto(DTOAltaTipoGasto dto)
        {
            TipoGasto tipoGasto = new TipoGasto();
            tipoGasto.Nombre = dto.Nombre;
            tipoGasto.Descripcion = dto.Descripcion;
            return tipoGasto;
        }

        public static DTOTipoGasto FromTipoGastoToDTOTipoGasto(TipoGasto tipoGasto)
        {
            DTOTipoGasto dto = new DTOTipoGasto();
            dto.Id = tipoGasto.Id;
            dto.Nombre = tipoGasto.Nombre;
            dto.Descripcion = tipoGasto.Descripcion;
            dto.Activo = tipoGasto.Activo;
            return dto;
        }

        public static List<DTOTipoGasto> FromListTipoGastoToListDTOTipoGasto(List<TipoGasto> tiposGasto)
        {
            List<DTOTipoGasto> dtos = new List<DTOTipoGasto>();
            foreach (var tipoGasto in tiposGasto)
            {
                dtos.Add(FromTipoGastoToDTOTipoGasto(tipoGasto));
            }
            return dtos;
        }
    }
}
