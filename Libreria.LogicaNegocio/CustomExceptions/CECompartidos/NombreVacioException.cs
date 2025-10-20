namespace Libreria.LogicaNegocio.CustomExceptions.CEUusario;

public class NombreVacioException : Exception


{
    public NombreVacioException()
    {
        
    }

    public NombreVacioException(string? message) : base(message)
    {
        
    }
    
}