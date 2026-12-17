namespace ProyectoFinalCsBasico.Domain.Exceptions;

public sealed class OperacionVentaException : Exception
{
    public OperacionVentaException(string message) : base(message)
    {
    }
}
