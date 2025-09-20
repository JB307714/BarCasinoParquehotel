using Libreria.DTOs.DTOs.TipoGastoDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria.LogicaAplicacion.ICasosUso.ICUTipoGasto
{
    public interface ICUAltaTipoGasto 
    {
        public void AltaTipoGasto(DTOAltaTipoGasto nuevo);
    }
}
