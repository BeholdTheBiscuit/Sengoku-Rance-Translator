using System.Text.RegularExpressions;

namespace SengokuRanceTranslator;

/// <summary>A raw dump entry with section and occurrence count.</summary>
public sealed class DumpEntry
{
    public char Type { get; set; }
    public int Id { get; set; }
    public string Value { get; set; } = "";
    public string Section { get; set; } = "";
    public int Occurrences { get; set; } = 1;
    public string Key => $"{Type}:{Id}";
}

/// <summary>
/// Reads and writes the AliceTools text format (.ain dump/import).
/// Each line is either  s[123] = "text"  or  ;s[123] = "text" (commented).
/// Sections are lines  ; FunctionName  (not assignments).
/// </summary>
public static class DumpCatalog
{
    // One assignment per line; text is greedy up to the last quote.
    private static readonly Regex LineRx = new(
        @"^(?<c>;)?(?<t>[sm])\[(?<id>\d+)\]\s*=\s*""(?<v>.*)""\s*$",
        RegexOptions.Compiled);

    private static readonly Regex SectionRx = new(@"^;\s*(?<name>\S.*)$", RegexOptions.Compiled);

    public static List<CatalogEntry> Parse(string dump)
    {
        var map = new Dictionary<string, CatalogEntry>();
        var order = new List<string>();

        foreach (var raw in dump.Replace("\r\n", "\n").Split('\n'))
        {
            var m = LineRx.Match(raw);
            if (!m.Success) continue;

            var type = m.Groups["t"].Value[0];
            var id = int.Parse(m.Groups["id"].Value);
            var value = m.Groups["v"].Value;
            var commented = m.Groups["c"].Success;
            var key = $"{type}:{id}";

            if (!map.TryGetValue(key, out var e))
            {
                e = new CatalogEntry { Type = type, Id = id };
                map[key] = e;
                order.Add(key);
            }

            if (commented)
            {
                if (string.IsNullOrEmpty(e.Original)) e.Original = value;
            }
            else
            {
                e.Translation = value;
                if (string.IsNullOrEmpty(e.Original)) e.Original = value;
            }
        }

        return order.Select(k => map[k]).ToList();
    }

    /// <summary>
    /// Detailed analysis: one entry per key, with first-occurrence section
    /// and occurrence count (a key may appear in multiple functions).
    /// </summary>
    public static List<DumpEntry> ParseDetailed(string dump)
    {
        var map = new Dictionary<string, DumpEntry>();
        var order = new List<string>();
        var section = "";

        foreach (var raw in dump.Replace("\r\n", "\n").Split('\n'))
        {
            var m = LineRx.Match(raw);
            if (!m.Success)
            {
                var s = SectionRx.Match(raw);
                if (s.Success) section = s.Groups["name"].Value.Trim();
                continue;
            }

            var type = m.Groups["t"].Value[0];
            var id = int.Parse(m.Groups["id"].Value);
            var key = $"{type}:{id}";

            if (!map.TryGetValue(key, out var e))
            {
                e = new DumpEntry { Type = type, Id = id, Value = m.Groups["v"].Value, Section = section };
                map[key] = e;
                order.Add(key);
            }
            else
            {
                e.Occurrences++;
                // The section stays the first occurrence's section.
            }
        }

        return order.Select(k => map[k]).ToList();
    }

    /// <summary>
    /// Writes the import file: only entries with a non-empty translation
    /// are activated (without the leading ';'); the others stay commented.
    /// </summary>
    public static string Write(IEnumerable<CatalogEntry> entries)
    {
        var sb = new System.Text.StringBuilder();
        foreach (var e in entries)
        {
            if (!string.IsNullOrEmpty(e.Translation))
                sb.Append(e.Type).Append('[').Append(e.Id).Append("] = \"")
                  .Append(e.Translation).Append('"').Append('\n');
            else
                sb.Append(';').Append(e.Type).Append('[').Append(e.Id).Append("] = \"")
                  .Append(e.Original).Append('"').Append('\n');
        }
        return sb.ToString();
    }

    /// <summary>Counts the %s / %d / %% placeholders (ignores %%).</summary>
    public static int CountPlaceholders(string s)
    {
        int count = 0;
        for (int i = 0; i < s.Length; i++)
        {
            if (s[i] != '%') continue;
            if (i + 1 < s.Length && s[i + 1] == '%') { i++; continue; }
            count++;
        }
        return count;
    }
}