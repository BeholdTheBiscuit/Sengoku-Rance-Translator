using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace SengokuRanceTranslator;

/// <summary>Filter for the catalog view.</summary>
public sealed class CatalogFilter
{
    public string Search { get; set; } = "";
    public string Type { get; set; } = "all";   // all | s | m
    public string Status { get; set; } = "all"; // all | todo | translated | approved | skip
    public string Purpose { get; set; } = "all";   // all | ui | error | debug | name | format | technical | unknown
    public bool OnlyTranslatable { get; set; }
}

/// <summary>
/// Canonical SQLite catalog: one row per key, immutable original,
/// separate translation, status and editable translatable flag.
/// </summary>
public sealed partial class CatalogDb : IDisposable
{
    /// <summary>
    /// Enable learning of classification patterns from manual bulk actions.
    /// Default: false in Release builds, true in Debug. Can be overridden at runtime.
    /// </summary>
    public static bool EnableLearning
    {
        get
        {
#if DEBUG
            return _enableLearning;
#else
            return _enableLearning;
#endif
        }
        set => _enableLearning = value;
    }
    private static bool _enableLearning = false;

    private readonly SqliteConnection _cn;
    // Classification hints cache: loaded once, used during MergeDump.
    // Key = "pattern_type|pattern_value", Value = (translatable, status, confidence)
    private Dictionary<string, (bool translatable, string status, int confidence)>? _hintsCache;

    public CatalogDb(string path)
    {
        _cn = new SqliteConnection($"Data Source={path}");
        _cn.Open();
        Init();
    }

    public void BackupTo(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var fullPath = Path.GetFullPath(path);
        if (string.Equals(fullPath, Path.GetFullPath(_cn.DataSource), StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Backup path must differ from the catalog database.", nameof(path));
        if (File.Exists(fullPath)) throw new IOException($"Backup already exists: {fullPath}");
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);

        var connectionString = new SqliteConnectionStringBuilder { DataSource = fullPath }.ToString();
        using var destination = new SqliteConnection(connectionString);
        destination.Open();
        _cn.BackupDatabase(destination);
    }

    private void Init()
    {
        using (var cmd = _cn.CreateCommand())
        {
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS entries (
                    key          TEXT PRIMARY KEY,
                    type         TEXT NOT NULL,
                    id           INTEGER NOT NULL,
                    section      TEXT NOT NULL DEFAULT '',
                    occurrences  INTEGER NOT NULL DEFAULT 1,
                    original     TEXT NOT NULL DEFAULT '',
                    translation  TEXT NOT NULL DEFAULT '',
                    translatable INTEGER NOT NULL DEFAULT 1,
                    status       TEXT NOT NULL DEFAULT 'todo',
                    notes        TEXT NOT NULL DEFAULT '',
                    in_dump      INTEGER NOT NULL DEFAULT 1,
                    manual       INTEGER NOT NULL DEFAULT 0,
                    purpose      TEXT NOT NULL DEFAULT 'unknown',
                    updated      TEXT NOT NULL DEFAULT ''
                );
                CREATE INDEX IF NOT EXISTS idx_entries_status ON entries(status);
                CREATE INDEX IF NOT EXISTS idx_entries_type ON entries(type);
                CREATE INDEX IF NOT EXISTS idx_entries_purpose ON entries(purpose);
                """;
            cmd.ExecuteNonQuery();
        }

        // Migration from previous versions: add manual and purpose columns.
        bool hasManual = false;
        bool hasPurpose = false;
        using (var check = _cn.CreateCommand())
        {
            check.CommandText = "PRAGMA table_info(entries)";
            using var r = check.ExecuteReader();
            while (r.Read())
            {
                var name = r.GetString(1);
                if (name.Equals("manual", StringComparison.OrdinalIgnoreCase)) hasManual = true;
                if (name.Equals("purpose", StringComparison.OrdinalIgnoreCase)) hasPurpose = true;
            }
        }

        if (!hasManual)
        {
            using var alt = _cn.CreateCommand();
            alt.CommandText = "ALTER TABLE entries ADD COLUMN manual INTEGER NOT NULL DEFAULT 0";
            alt.ExecuteNonQuery();
            // Preserve any work done before the migration.
            alt.CommandText = "UPDATE entries SET manual = 1 WHERE status = 'approved' OR translation <> ''";
            alt.ExecuteNonQuery();
        }

        if (!hasPurpose)
        {
            using var alt = _cn.CreateCommand();
            alt.CommandText = "ALTER TABLE entries ADD COLUMN purpose TEXT NOT NULL DEFAULT 'unknown'";
            alt.ExecuteNonQuery();
        }

        // Classification hints table: stores patterns learned from manual corrections.
        using (var hints = _cn.CreateCommand())
        {
            hints.CommandText = """
                CREATE TABLE IF NOT EXISTS classification_hints (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    pattern_type TEXT NOT NULL,  -- 'section_prefix' | 'key_prefix' | 'original_substring' | 'exact_key'
                    pattern_value TEXT NOT NULL,
                    translatable  INTEGER NOT NULL,  -- 0 = skip, 1 = todo
                    status        TEXT NOT NULL,     -- 'todo' | 'skip' | 'translated' (translated only by hand)
                    confidence    INTEGER NOT NULL DEFAULT 1,  -- how many times this pattern was confirmed
                    created_at    TEXT NOT NULL DEFAULT (datetime('now')),
                    UNIQUE(pattern_type, pattern_value)
                );
                CREATE INDEX IF NOT EXISTS idx_hints_confidence ON classification_hints(confidence DESC);
                """;
            hints.ExecuteNonQuery();
        }

        // Workflow status rename: review -> translated (before approval), done -> approved (exported).
        using (var rename = _cn.CreateCommand())
        {
            rename.CommandText = """
                UPDATE entries SET status = CASE status
                    WHEN 'review' THEN 'translated'
                    WHEN 'done' THEN 'approved'
                    ELSE status
                END
                WHERE status IN ('review', 'done');
                UPDATE classification_hints SET status = CASE status
                    WHEN 'review' THEN 'translated'
                    WHEN 'done' THEN 'approved'
                    ELSE status
                END
                WHERE status IN ('review', 'done');
                """;
            rename.ExecuteNonQuery();
        }
    }

    /// <summary>Loads classification hints from DB into memory cache.</summary>
    private void LoadHintsCache()
    {
        _hintsCache = new Dictionary<string, (bool, string, int)>(StringComparer.Ordinal);
        if (!EnableLearning) return; // Learning disabled: don't load hints
        
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "SELECT pattern_type, pattern_value, translatable, status, confidence FROM classification_hints";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var key = r.GetString(0) + "|" + r.GetString(1);
            var tr = r.GetInt32(2) == 1;
            var st = r.GetString(3);
            // Automatic classification never emits 'translated' (manual-only status).
            if (st == "translated") st = tr ? "todo" : "skip";
            var conf = r.GetInt32(4);
            // Keep the highest-confidence entry for each pattern
            if (!_hintsCache.TryGetValue(key, out var existing) || conf > existing.Item3)
            {
                _hintsCache[key] = (tr, st, conf);
            }
        }
    }

    /// <summary>Tries to classify an entry using learned hints. Returns null if no hint matches.</summary>
    private (bool translatable, string status)? TryClassifyFromHints(char type, string key, string section, string original)
    {
        if (_hintsCache == null || _hintsCache.Count == 0) return null;

        // 1. Exact key match (highest priority)
        var exactKey = "exact_key|" + key;
        if (_hintsCache.TryGetValue(exactKey, out var hint)) return (hint.Item1, hint.Item2);

        // 2. Key prefix (e.g., "s:9" or "m:10")
        var keyPrefix = "key_prefix|" + key.Substring(0, key.IndexOf(']') + 1);
        if (_hintsCache.TryGetValue(keyPrefix, out hint)) return (hint.Item1, hint.Item2);

        // 3. Section prefix (e.g., "src/多田/" or "src/System/")
        if (!string.IsNullOrEmpty(section))
        {
            var secPrefix = "section_prefix|" + section;
            if (_hintsCache.TryGetValue(secPrefix, out hint)) return (hint.Item1, hint.Item2);
        }

        // 4. Original substring (for recurring phrases like "Debug", "Error", etc.)
        if (!string.IsNullOrEmpty(original))
        {
            foreach (var kvp in _hintsCache)
            {
                if (kvp.Key.StartsWith("original_substring|", StringComparison.Ordinal))
                {
                    var pattern = kvp.Key.Substring("original_substring|".Length);
                    if (original.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                        return (kvp.Value.Item1, kvp.Value.Item2);
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Non-destructive merge with a new dump: adds new keys,
    /// updates original/occurrences only if missing, preserves translations and status.
    /// Entries not marked manually are reclassified with the current rules.
    /// Learned classification hints are applied first, then fallback to Classifier.
    /// </summary>
    public (int Added, int Updated, int Obsolete) MergeDump(string dump)
    {
        // Load learned hints once per merge
        LoadHintsCache();

        var entries = DumpCatalog.ParseDetailed(dump);
        var existing = new HashSet<string>();
        using (var read = _cn.CreateCommand())
        {
            read.CommandText = "SELECT key FROM entries";
            using var r = read.ExecuteReader();
            while (r.Read()) existing.Add(r.GetString(0));
        }

        int added = 0, updated = 0;
        using var tx = _cn.BeginTransaction();
        using (var cmd = _cn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE entries SET in_dump = 0";
            cmd.ExecuteNonQuery();

            cmd.CommandText = """
                INSERT INTO entries (key,type,id,section,occurrences,original,translatable,status,manual,in_dump,updated)
                VALUES ($key,$type,$id,$section,$occ,$orig,$tr,$status,0,1,$upd)
                ON CONFLICT(key) DO UPDATE SET
                    occurrences = excluded.occurrences,
                    section     = CASE WHEN entries.section = '' THEN excluded.section ELSE entries.section END,
                    original    = CASE WHEN entries.original = '' THEN excluded.original ELSE entries.original END,
                    translatable = CASE WHEN entries.manual = 1 THEN entries.translatable ELSE excluded.translatable END,
                    status       = CASE WHEN entries.manual = 1 THEN entries.status       ELSE excluded.status       END,
                    in_dump     = 1
                """;
            foreach (var e in entries)
            {
                // Try learned hints first, then fallback to automatic classifier
                var hint = TryClassifyFromHints(e.Type, e.Key, e.Section, e.Value);
                var (tr, st) = hint ?? Classifier.Classify(e.Type, e.Value);
                
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("$key", e.Key);
                cmd.Parameters.AddWithValue("$type", e.Type.ToString());
                cmd.Parameters.AddWithValue("$id", e.Id);
                cmd.Parameters.AddWithValue("$section", e.Section);
                cmd.Parameters.AddWithValue("$occ", e.Occurrences);
                cmd.Parameters.AddWithValue("$orig", e.Value);
                cmd.Parameters.AddWithValue("$tr", tr ? 1 : 0);
                cmd.Parameters.AddWithValue("$status", st);
                cmd.Parameters.AddWithValue("$upd", DateTime.Now.ToString("s"));
                cmd.ExecuteNonQuery();

                if (existing.Contains(e.Key)) updated++; else added++;
            }
        }
        tx.Commit();

        int obsolete = 0;
        using (var cmd = _cn.CreateCommand())
        {
            cmd.CommandText = "SELECT COUNT(*) FROM entries WHERE in_dump = 0";
            obsolete = Convert.ToInt32(cmd.ExecuteScalar());
        }

        return (added, updated, obsolete);
    }

    private static void ApplyFilter(CatalogFilter f, SqliteCommand cmd)
    {
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            cmd.CommandText += " AND (key LIKE $q OR original LIKE $q OR translation LIKE $q OR section LIKE $q)";
            cmd.Parameters.AddWithValue("$q", "%" + f.Search + "%");
        }
        if (f.Type is "s" or "m")
        {
            cmd.CommandText += " AND type = $type";
            cmd.Parameters.AddWithValue("$type", f.Type);
        }
        if (f.Status is "todo" or "translated" or "approved" or "skip")
        {
            cmd.CommandText += " AND status = $status";
            cmd.Parameters.AddWithValue("$status", f.Status);
        }
        if (f.Purpose is "ui" or "error" or "debug" or "name" or "format" or "technical" or "unknown")
        {
            cmd.CommandText += " AND purpose = $purpose";
            cmd.Parameters.AddWithValue("$purpose", f.Purpose);
        }
        if (f.OnlyTranslatable) cmd.CommandText += " AND translatable = 1";
    }

    private List<CatalogRow> QueryInternal(CatalogFilter f, int? limit, int? offset)
    {
        var list = new List<CatalogRow>();
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "SELECT key,type,id,section,occurrences,original,translation,translatable,status,notes,purpose FROM entries WHERE 1=1";
        ApplyFilter(f, cmd);
        cmd.CommandText += " ORDER BY type, id";
        if (limit is int l)
        {
            cmd.CommandText += " LIMIT $limit";
            cmd.Parameters.AddWithValue("$limit", l);
        }
        if (offset is int o)
        {
            cmd.CommandText += " OFFSET $offset";
            cmd.Parameters.AddWithValue("$offset", o);
        }

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CatalogRow
            {
                Key = r.GetString(0),
                Type = r.GetString(1)[0],
                Id = r.GetInt32(2),
                Section = r.GetString(3),
                Occurrences = r.GetInt32(4),
                Original = r.GetString(5),
                Translation = r.GetString(6),
                Translatable = r.GetInt32(7) != 0,
                Status = r.GetString(8),
                Notes = r.GetString(9),
                Purpose = r.GetString(10),
            });
        }
        return list;
    }

    /// <summary>Returns the rows matching the filter.</summary>
    public List<CatalogRow> Query(CatalogFilter f) => QueryInternal(f, null, null);

    /// <summary>Returns one page of rows matching the filter.</summary>
    public List<CatalogRow> QueryPaged(CatalogFilter f, int page, int pageSize)
        => QueryInternal(f, pageSize, page * pageSize);

    /// <summary>Counts the rows matching the filter.</summary>
    public int CountFiltered(CatalogFilter f)
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM entries WHERE 1=1";
        ApplyFilter(f, cmd);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Total number of entries.</summary>
    public int CountAll()
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM entries";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    /// <summary>Counts entries by purpose (diagnostic helper).</summary>
    public string PurposeCounts()
    {
        var rows = Query(new CatalogFilter());
        return string.Join("\n", rows.GroupBy(r => r.Purpose)
            .OrderByDescending(g => g.Count())
            .Select(g => $"{g.Key}\t{g.Count()}"));
    }

    /// <summary>Updates the translation for a key and advances its workflow status.</summary>
    public void UpdateTranslation(string key, string text)
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = """
            UPDATE entries
            SET translation = $t, manual = 1, updated = $u,
                status = CASE
                    WHEN $t <> '' AND status = 'todo' THEN 'translated'
                    WHEN $t = '' AND status = 'translated' THEN 'todo'
                    ELSE status
                END
            WHERE key = $k
            """;
        cmd.Parameters.AddWithValue("$t", text);
        cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("s"));
        cmd.Parameters.AddWithValue("$k", key);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Sets the translatable flag and status for a key.</summary>
    public void SetTranslatable(string key, bool value, string status)
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "UPDATE entries SET translatable = $v, status = $s, manual = 1, updated = $u WHERE key = $k";
        cmd.Parameters.AddWithValue("$v", value ? 1 : 0);
        cmd.Parameters.AddWithValue("$s", status);
        cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("s"));
        cmd.Parameters.AddWithValue("$k", key);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Updates the free-text notes for a key.</summary>
    public void UpdateNotes(string key, string text)
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "UPDATE entries SET notes = $n, updated = $u WHERE key = $k";
        cmd.Parameters.AddWithValue("$n", text);
        cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("s"));
        cmd.Parameters.AddWithValue("$k", key);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Updates the purpose for a key.</summary>
    public void UpdatePurpose(string key, string purpose)
    {
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = "UPDATE entries SET purpose = $p, updated = $u WHERE key = $k";
        cmd.Parameters.AddWithValue("$p", purpose);
        cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("s"));
        cmd.Parameters.AddWithValue("$k", key);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Sets the status on many keys in one transaction and learns classification patterns.</summary>
    public int BulkSetStatus(IEnumerable<string> keys, string status)
    {
        var list = keys.Distinct().ToList();
        var setClause = status switch
        {
            "skip" => "status = $v, translatable = 0, manual = 1",
            "approved" => "status = $v, translatable = 1, manual = 1",
            "translated" => "status = $v, translatable = 1, manual = 1",
            "todo" => "status = $v, translatable = 1, manual = 1",
            _ => "status = $v, manual = 1",
        };
        int affected = BulkUpdate(list, setClause, ("$v", status));

        // Learn patterns from this bulk action
        if (affected > 0 && (status == "todo" || status == "skip"))
        {
            LearnFromBulkAction(list, status == "todo");
        }
        return affected;
    }

    /// <summary>Extracts generalizable patterns from manually classified keys and stores them as hints.</summary>
    private void LearnFromBulkAction(List<string> keys, bool translatable)
    {
        if (!EnableLearning) return; // Learning disabled
        
        var status = translatable ? "todo" : "skip";
        var toInsert = new List<(string type, string value, bool tr, string st)>();

        using var tx = _cn.BeginTransaction();
        using var read = _cn.CreateCommand();
        read.Transaction = tx;
        read.CommandText = "SELECT key, type, id, section, original FROM entries WHERE key IN (" + string.Join(",", keys.Select((_, i) => "$k" + i)) + ")";
        for (int i = 0; i < keys.Count; i++)
            read.Parameters.AddWithValue("$k" + i, keys[i]);

        using var r = read.ExecuteReader();
        while (r.Read())
        {
            var key = r.GetString(0);
            var type = r.GetString(1)[0];
            var id = r.GetInt32(2);
            var section = r.IsDBNull(3) ? "" : r.GetString(3);
            var original = r.IsDBNull(4) ? "" : r.GetString(4);

            // 1. Exact key (highest specificity)
            toInsert.Add(("exact_key", key, translatable, status));

            // 2. Key prefix (e.g., "s:9", "m:10")
            var bracket = key.IndexOf(']');
            if (bracket > 0)
            {
                var prefix = key.Substring(0, bracket + 1); // "s:953]"
                toInsert.Add(("key_prefix", prefix, translatable, status));
            }

            // 3. Section prefix (first path component, e.g., "src/多田/")
            if (!string.IsNullOrEmpty(section))
            {
                var secParts = section.Split('/', StringSplitOptions.RemoveEmptyEntries);
                if (secParts.Length >= 2)
                {
                    var secPrefix = secParts[0] + "/" + secParts[1] + "/"; // "src/多田/"
                    toInsert.Add(("section_prefix", secPrefix, translatable, status));
                }
            }

            // 4. Original substring (for recurring diagnostic phrases)
            if (!string.IsNullOrEmpty(original))
            {
                // Extract meaningful substrings: words > 3 chars, not just placeholders
                var words = original.Split(new[] { ' ', '\t', '@', '\\', '%', '(', ')', '[', ']', '{', '}', '<', '>', '"', '\'', ':', ';', ',', '.', '!', '?', '/', '\\', '|', '=', '+', '-', '*', '&', '^', '#', '~', '`', '|' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var w in words)
                {
                    if (w.Length >= 4 && !w.All(char.IsDigit) && !w.All(c => c == '%' || c == 's' || c == 'd'))
                    {
                        toInsert.Add(("original_substring", w, translatable, status));
                    }
                }
            }
        }

        // Upsert hints: insert new or increment confidence
        using var insert = _cn.CreateCommand();
        insert.Transaction = tx;
        insert.CommandText = """
            INSERT INTO classification_hints (pattern_type, pattern_value, translatable, status, confidence)
            VALUES ($type, $value, $tr, $st, 1)
            ON CONFLICT(pattern_type, pattern_value) DO UPDATE SET
                confidence = confidence + 1,
                translatable = excluded.translatable,
                status = excluded.status
            """;
        foreach (var (ptype, pvalue, tr, st) in toInsert.Distinct())
        {
            insert.Parameters.Clear();
            insert.Parameters.AddWithValue("$type", ptype);
            insert.Parameters.AddWithValue("$value", pvalue);
            insert.Parameters.AddWithValue("$tr", tr ? 1 : 0);
            insert.Parameters.AddWithValue("$st", st);
            insert.ExecuteNonQuery();
        }
        tx.Commit();

        // Invalidate cache so next MergeDump reloads
        _hintsCache = null;
    }

    /// <summary>Sets the translatable flag on many keys.</summary>
    public int BulkSetTranslatable(IEnumerable<string> keys, bool value)
    {
        return BulkUpdate(keys, "translatable = $v, manual = 1", ("$v", value ? 1 : 0));
    }

    /// <summary>Clears the translation on many keys.</summary>
    public int BulkClearTranslation(IEnumerable<string> keys)
    {
        return BulkUpdate(keys, "translation = '', manual = 1, status = CASE WHEN status = 'translated' THEN 'todo' ELSE status END", null);
    }

    /// <summary>Sets the purpose on many keys.</summary>
    public int BulkSetPurpose(IEnumerable<string> keys, string purpose)
    {
        return BulkUpdate(keys, "purpose = $v", ("$v", purpose));
    }

    private int BulkUpdate(IEnumerable<string> keys, string setClause, (string, object)? extra)
    {
        var list = keys.Distinct().ToList();
        if (list.Count == 0) return 0;

        int total = 0;
        using var tx = _cn.BeginTransaction();
        foreach (var chunk in list.Chunk(500))
        {
            using var cmd = _cn.CreateCommand();
            cmd.Transaction = tx;
            var placeholders = string.Join(",", chunk.Select((_, i) => $"$k{i}"));
            cmd.CommandText = $"UPDATE entries SET {setClause} WHERE key IN ({placeholders})";
            for (int i = 0; i < chunk.Length; i++)
                cmd.Parameters.AddWithValue($"$k{i}", chunk[i]);
            if (extra is { } e) cmd.Parameters.AddWithValue(e.Item1, e.Item2);
            total += cmd.ExecuteNonQuery();
        }
        tx.Commit();
        return total;
    }

    /// <summary>Recomputes the classification for entries not marked manually.</summary>
    public int ReclassifyAll()
    {
        var rows = new List<(string Key, char Type, string Original)>();
        using (var read = _cn.CreateCommand())
        {
            read.CommandText = "SELECT key,type,original FROM entries WHERE manual = 0";
            using var r = read.ExecuteReader();
            while (r.Read())
                rows.Add((r.GetString(0), r.GetString(1)[0], r.GetString(2)));
        }

        int n = 0;
        using var tx = _cn.BeginTransaction();
        using (var cmd = _cn.CreateCommand())
        {
            cmd.Transaction = tx;
            cmd.CommandText = "UPDATE entries SET translatable = $tr, status = $st, updated = $u WHERE key = $k";
            foreach (var (key, type, original) in rows)
            {
                var (tr, st) = Classifier.Classify(type, original);
                cmd.Parameters.Clear();
                cmd.Parameters.AddWithValue("$tr", tr ? 1 : 0);
                cmd.Parameters.AddWithValue("$st", st);
                cmd.Parameters.AddWithValue("$u", DateTime.Now.ToString("s"));
                cmd.Parameters.AddWithValue("$k", key);
                cmd.ExecuteNonQuery();
                n++;
            }
        }
        tx.Commit();
        return n;
    }

    /// <summary>Entries ready for import: non-empty translation and status 'approved'.</summary>
    public List<CatalogEntry> ExportEntries()
    {
        var list = new List<CatalogEntry>();
        using var cmd = _cn.CreateCommand();
        cmd.CommandText = """
            SELECT type,id,original,translation FROM entries
            WHERE status = 'approved' AND translation <> ''
            ORDER BY type,id
            """;
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CatalogEntry
            {
                Type = r.GetString(0)[0],
                Id = r.GetInt32(1),
                Original = r.GetString(2),
                Translation = r.GetString(3),
            });
        }
        return list;
    }

    /// <summary>Releases the database connection.</summary>
    public void Dispose() => _cn.Dispose();
}