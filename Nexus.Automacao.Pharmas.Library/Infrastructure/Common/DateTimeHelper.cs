namespace Nexus.Automacao.Pharmas.Library.Infrastructure.Common;

/// <summary>
/// Helper para obter data/hora no fuso de Brasilia, independente do SO do container
/// </summary>
public static class DateTimeHelper
{
    private static readonly TimeZoneInfo _brasiliaZone = GetBrasiliaZone();

    /// <summary>
    /// Retorna DateTime.Now no fuso de Brasilia (UTC-3)
    /// </summary>
    public static DateTime BrasiliaAgora => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _brasiliaZone);

    private static TimeZoneInfo GetBrasiliaZone()
    {
        // Linux usa "America/Sao_Paulo", Windows usa "E. South America Standard Time"
        try { return TimeZoneInfo.FindSystemTimeZoneById("America/Sao_Paulo"); }
        catch { return TimeZoneInfo.FindSystemTimeZoneById("E. South America Standard Time"); }
    }
}
