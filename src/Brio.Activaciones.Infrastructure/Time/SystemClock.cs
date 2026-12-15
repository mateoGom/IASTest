using Brio.Activaciones.Application.Abstractions;

namespace Brio.Activaciones.Infrastructure.Time;

internal sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
