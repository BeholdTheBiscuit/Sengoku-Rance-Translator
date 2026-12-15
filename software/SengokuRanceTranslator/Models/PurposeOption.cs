namespace SengokuRanceTranslator;

/// <summary>
/// An internal purpose code together with the English label shown in the UI.
/// The catalog keeps storing the internal code, so existing databases stay compatible.
/// </summary>
public sealed record PurposeOption(string Value, string Display)
{
    public override string ToString() => Display;
}

/// <summary>Known purpose codes and their English display labels.</summary>
public static class PurposeLabels
{
    public static readonly PurposeOption[] All =
    {
        new("All", "All"),
        new("ui", "UI"),
        new("error", "Error"),
        new("debug", "Debug"),
        new("name", "Name"),
        new("format", "Format"),
        new("technical", "Technical"),
        new("unknown", "Unknown"),
    };

    /// <summary>Options for the editable grid column (no "All" entry).</summary>
    public static readonly PurposeOption[] Editable = All[1..];

    /// <summary>Maps an English display label back to the internal catalog code.</summary>
    public static string ToValue(string display)
    {
        foreach (var option in All)
            if (string.Equals(option.Display, display, StringComparison.OrdinalIgnoreCase))
                return option.Value;
        return "All";
    }
}
