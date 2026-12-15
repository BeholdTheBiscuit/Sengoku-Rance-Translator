namespace SengokuRanceTranslator;

/// <summary>Canonical catalog row (one per s/m key).</summary>
public sealed class CatalogRow
{
    public string Key { get; set; } = "";
    public char Type { get; set; }
    public int Id { get; set; }
    public string Section { get; set; } = "";
    public int Occurrences { get; set; }
    public string Original { get; set; } = "";
    public string Translation { get; set; } = "";
    public bool Translatable { get; set; }
    public string Status { get; set; } = "todo";
    public string Notes { get; set; } = "";
    public string Purpose { get; set; } = "unknown";
}