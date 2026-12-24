namespace CasaDelSoul.Api.Options;

/// <summary>
/// Prüft beim Start, ob alle geheimen Einstellungen zur Laufzeit gesetzt sind. Zugangsdaten gehören nie in
/// das Repository. Meldungen nennen nur die Namen der Einstellungen, nie deren Werte.
/// </summary>
public static class RuntimeSecrets
{
    /// <summary>Platzhalter aus den Beispieldateien. Gilt als "nicht gesetzt".</summary>
    private const string Placeholder = "BITTE_SETZEN";
    /// <summary>Ohne diese Werte startet die Anwendung außerhalb von Development nicht.</summary>
    private static readonly string[] Required =
    [
        "ConnectionStrings:DefaultConnection",
    ];

    public static void EnsureRuntimeSecrets(this WebApplicationBuilder builder)
    {
        var config = builder.Configuration;

        if (builder.Environment.IsDevelopment())
            return;

        var problems = Required
            .Where(key => !IsSet(config[key]))
            .Select(key => $"{key} (Umgebungsvariable {ToEnvironmentVariable(key)})")
            .ToList();

        if (problems.Count > 0)
            throw new InvalidOperationException(
                "Start abgebrochen, diese Einstellungen fehlen oder sind ungültig: " + string.Join(", ", problems)
                + ". Siehe SERVER-EINSTELLUNGEN.md.");
    }

    private static bool IsSet(string? value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Contains(Placeholder, StringComparison.OrdinalIgnoreCase);

    private static string ToEnvironmentVariable(string key) => key.Replace(":", "__");
}
