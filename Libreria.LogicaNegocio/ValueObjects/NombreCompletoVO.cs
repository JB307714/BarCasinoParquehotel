using System.ComponentModel.DataAnnotations.Schema;
using Libreria.LogicaNegocio.CustomExceptions.CECompartidos;

namespace Libreria.LogicaNegocio.ValueObjects;

[ComplexType]
public record NombreCompletoVO
{
    public string Nombre { get; set; }
    public string Apellido { get; set; }

    public NombreCompletoVO()
    {
        
    }

    public NombreCompletoVO(string nombre, string apellido)
    {
        if (string.IsNullOrEmpty(nombre))
        {
            throw new DatosInvalidosException("El nombre no puede estar vacio");
        }

        if (string.IsNullOrEmpty(apellido))
        {
            throw new DatosInvalidosException("El apellido no puede estar vacio");
        }
        Nombre = nombre;
        Apellido = apellido;
    }
}