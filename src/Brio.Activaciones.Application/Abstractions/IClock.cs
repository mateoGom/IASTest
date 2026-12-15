namespace Brio.Activaciones.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
