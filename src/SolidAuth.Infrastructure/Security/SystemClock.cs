using SolidAuth.Application.Abstractions;

namespace SolidAuth.Infrastructure.Security;

/// <summary>Reloj del sistema. En tests se reemplaza por un reloj fijo.</summary>
public sealed class SystemClock : IClock
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
