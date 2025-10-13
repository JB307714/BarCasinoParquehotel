using Libreria.DTOs.DTOs.MetodoPagoDTO;
using Libreria.LogicaNegocio.Entidades;

namespace Libreria.DTOs.Mappers;

public class MapperMetodoPago
{
    public static MetodoPago FromDTOAltaMetodoPagoTOMetodoPago(DTOAltaMetodoPago dto)
    {
        MetodoPago metodo = new MetodoPago();
        metodo.Nombre = dto.Nombre;
        return metodo;
        
        
    }

    public static DTOMetodoPago FromMetodoPagoToDTOMetodoPago(MetodoPago metodo)
    {
        DTOMetodoPago dto = new DTOMetodoPago();
        dto.Id = metodo.Id;
        dto.Nombre = metodo.Nombre;
         
        
        return dto;
    }

    public static List<DTOMetodoPago> FromListMetodoPagoToListDTOMetodoPago(List<MetodoPago> metodos)
    {
        List<DTOMetodoPago> dtos = new List<DTOMetodoPago>();
        foreach (var metodo in metodos)
        {
            dtos.Add(FromMetodoPagoToDTOMetodoPago(metodo));
        }
        return dtos;
    }
}