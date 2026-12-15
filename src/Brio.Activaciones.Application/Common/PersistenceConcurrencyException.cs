namespace Brio.Activaciones.Application.Common;

public sealed class PersistenceConcurrencyException : Exception
{
    public PersistenceConcurrencyException(string message)
        : base(message)
    {
    }

    public PersistenceConcurrencyException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
