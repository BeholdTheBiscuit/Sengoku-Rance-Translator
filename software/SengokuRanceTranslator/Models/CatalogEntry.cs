namespace SengokuRanceTranslator;

/// <summary>
/// A text catalog entry: a string (s) or a message (m) from the .ain file.
/// Texts are kept in the raw AliceTools dump format
/// (e.g. \n stays two characters) so they can be reinserted without conversion.
/// </summary>
public sealed class CatalogEntry
{
    public char Type { get; set; } = 's';
    public int Id { get; set; }
    public string Original { get; set; } = "";
    public string Translation { get; set; } = "";

    public string Key => $"{Type}:{Id}";
}