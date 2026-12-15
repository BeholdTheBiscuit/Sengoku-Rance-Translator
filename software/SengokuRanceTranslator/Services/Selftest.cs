using System.Text;

namespace SengokuRanceTranslator;

/// <summary>Headless self-test of the catalog logic (used by --catalog-selftest).</summary>
public static class Selftest
{
    public static string ReportKeys(ProjectPaths p, string csv)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var all = db.Query(new CatalogFilter());
        var sb = new StringBuilder();
        foreach (var k in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var r = all.FirstOrDefault(x => x.Key == k);
            if (r is null) { sb.AppendLine($"{k}\tMISSING"); continue; }
            sb.AppendLine($"{k}\t{r.Section}\t{r.Original}");
        }
        return sb.ToString();
    }

    public static string SetNotes(ProjectPaths p, string key, string text)
    {
        using var db = new CatalogDb(p.CatalogDb);
        db.UpdateNotes(key, text);
        return $"notes set on {key}";
    }

    public static string BulkPurpose(ProjectPaths p, string purpose, string csv)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var keys = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var n = db.BulkSetPurpose(keys, purpose);
        return $"purpose '{purpose}' on {n} rows";
    }

    public static string SetPurpose(ProjectPaths p, string key, string purpose)
    {
        using var db = new CatalogDb(p.CatalogDb);
        db.UpdatePurpose(key, purpose);
        return $"purpose set on {key}";
    }

    public static string SetStatus(ProjectPaths p, string status, string csv)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var keys = csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var n = db.BulkSetStatus(keys, status);
        return $"set '{status}' on {n} rows";
    }

    public static string PurposeCounts(ProjectPaths p)
    {
        using var db = new CatalogDb(p.CatalogDb);
        return db.PurposeCounts();
    }

    public static string ListStatus(ProjectPaths p, string status)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var rows = db.Query(new CatalogFilter { Status = status });
        var sb = new StringBuilder();
        foreach (var r in rows)
            sb.AppendLine($"{r.Key}\t{r.Section}\t{r.Original}");
        return sb.ToString();
    }

    public static string CheckKeys(ProjectPaths p, string csv)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var all = db.Query(new CatalogFilter());
        var sb = new StringBuilder();
        foreach (var k in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var r = all.FirstOrDefault(x => x.Key == k);
            if (r is null) { sb.AppendLine($"{k}\tMISSING"); continue; }
            sb.AppendLine($"{k}\t{r.Status}\ttranslatable={r.Translatable}\t{r.Original}");
        }
        return sb.ToString();
    }

    public static string BuildReal(ProjectPaths p)
    {
        using var db = new CatalogDb(p.CatalogDb);
        var m = db.MergeDump(File.ReadAllText(p.DumpFile));
        var total = db.CountAll();
        var all = db.Query(new CatalogFilter());
        var tr = all.Count(r => r.Translatable);
        var todo = all.Count(r => r.Status == "todo");
        var translated = all.Count(r => r.Status == "translated");
        var skip = all.Count(r => r.Status == "skip");
        return $"added={m.Added} updated={m.Updated} obsolete={m.Obsolete} total={total} translatable={tr} todo={todo} translated={translated} skip={skip}";
    }

    public static string RunCatalog()
    {
        var tmp = Path.Combine(Path.GetTempPath(), "sr-cat-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tmp);
        var dbPath = Path.Combine(tmp, "cat.db");

        var dump = """
            ; main
            ;s[1] = "Start"
            ;s[2] = "Return"
            ;s[3] = "DrawGraph"
            ;s[4] = "C:\\foo\\bar.jaf"
            ;s[5] = "エラー:内部"
            ;s[6] = "v1.2"
            ;s[7] = "..."
            ;s[8] = "……"
            ;m[10] = "Accept"
            ;m[11] = "★"
            ;m[12] = "Official History Route"
            ;s[1] = "Start"
            """;

        var sb = new StringBuilder();
        using (var db = new CatalogDb(dbPath))
        {
            var m = db.MergeDump(dump);
            sb.AppendLine($"merge: added={m.Added} updated={m.Updated} obsolete={m.Obsolete}");

            var all = db.Query(new CatalogFilter());
            sb.AppendLine($"total={all.Count}");
            sb.AppendLine($"translatable={all.Count(r => r.Translatable)} translated={all.Count(r => r.Status == "translated")} skip={all.Count(r => r.Status == "skip")}");
            var s1 = all.First(r => r.Key == "s:1");
            sb.AppendLine($"s:1 occurrences={s1.Occurrences} section='{s1.Section}'");

            db.SetTranslatable("s:1", true, "todo");
            db.UpdateTranslation("s:1", "Start");
            var s1AfterText = db.Query(new CatalogFilter()).Single(r => r.Key == "s:1");
            sb.AppendLine($"s:1 after translation status={s1AfterText.Status}");
            db.BulkSetStatus(new[] { "s:1" }, "approved");
            var exp = db.ExportEntries();
            sb.AppendLine($"exported={exp.Count} first='{exp.FirstOrDefault()?.Translation}'");

            var m10 = all.First(r => r.Key == "m:10");
            var m11 = all.First(r => r.Key == "m:11");
            var s6 = all.First(r => r.Key == "s:6");
            sb.AppendLine($"m:10 translatable={m10.Translatable} status={m10.Status}");
            sb.AppendLine($"m:11 translatable={m11.Translatable} status={m11.Status}");
            sb.AppendLine($"s:6 translatable={s6.Translatable} status={s6.Status}");

            // Translatable checkbox → automatic status change
            db.SetTranslatable("m:11", true, "todo");
            var m11b = db.Query(new CatalogFilter()).First(r => r.Key == "m:11");
            db.BulkSetStatus(new[] { "m:11" }, "skip");
            var m11c = db.Query(new CatalogFilter()).First(r => r.Key == "m:11");
            sb.AppendLine($"m:11 after check → translatable={m11b.Translatable} status={m11b.Status}");
            sb.AppendLine($"m:11 after bulk skip → translatable={m11c.Translatable} status={m11c.Status}");

            var dialogueEllipsis = all.Single(r => r.Key == "s:7");
            var dialogueJapaneseEllipsis = all.Single(r => r.Key == "s:8");
            bool ok = all.Count == 11
                && m.Added == 11
                && s1.Occurrences == 2
                && s1AfterText.Status == "translated"
                && exp.Count == 1
                && exp[0].Translation == "Start"
                && m10.Translatable
                && !m11.Translatable
                && !s6.Translatable && s6.Status == "skip"
                && !dialogueEllipsis.Translatable && dialogueEllipsis.Status == "skip"
                && !dialogueJapaneseEllipsis.Translatable && dialogueJapaneseEllipsis.Status == "skip"
                && m11b.Translatable && m11b.Status == "todo"
                && !m11c.Translatable && m11c.Status == "skip";
            sb.AppendLine(ok ? "CATALOG TEST OK" : "CATALOG TEST FAILED");
        }

        try { Directory.Delete(tmp, true); } catch { }
        return sb.ToString();
    }

}
