namespace SengokuRanceTranslator;

/// <summary>
/// Working project paths. Defaults are computed by walking up from the executable
/// directory to the root containing the game copy and the tools folder.
/// The user can override every path in the GUI.
/// </summary>
public sealed class ProjectPaths
{
    public const string DumpFileName = "Rance7-dump.txt";
    public const string CatalogFileName = "Rance7-catalog.txt";
    public const string CatalogDbName = "Rance7-catalog.db";
    public const string BuildAinName = "Rance7.ain";

    public string Root { get; set; } = "";
    public string AliceExe { get; set; } = "";
    public string BaseAin { get; set; } = "";
    public string ProbeAin { get; set; } = "";
    public string ExtractDir { get; set; } = "";
    public string CatalogDir { get; set; } = "";
    public string BuildDir { get; set; } = "";
    public string DumpFile { get; set; } = "";
    public string CatalogFile { get; set; } = "";
    public string CatalogDb { get; set; } = "";
    public string BuildAin { get; set; } = "";

    public static ProjectPaths Detect()
    {
        var root = FindRoot(AppContext.BaseDirectory) ?? Directory.GetCurrentDirectory();
        var toolsDir = Path.Combine(root, "tools");
        var baseDir = Path.Combine(root, "game-base");
        var testDir = Path.Combine(root, "game-test");
        var textDir = Path.Combine(root, "text");
        var extractDir = Path.Combine(textDir, "extracted");
        var catalogDir = Path.Combine(textDir, "catalog");

        return new ProjectPaths
        {
            Root = root,
            AliceExe = Path.Combine(toolsDir, "alice-tools", "alice.exe"),
            BaseAin = Path.Combine(baseDir, "Rance7.ain"),
            ProbeAin = Path.Combine(testDir, "Rance7.ain"),
            ExtractDir = extractDir,
            CatalogDir = catalogDir,
            BuildDir = Path.Combine(root, "build"),
            DumpFile = Path.Combine(extractDir, DumpFileName),
            CatalogFile = Path.Combine(catalogDir, CatalogFileName),
            CatalogDb = Path.Combine(catalogDir, CatalogDbName),
            BuildAin = Path.Combine(root, "build", BuildAinName),
        };
    }

    private static string? FindRoot(string start)
    {
        var dir = new DirectoryInfo(start);
        while (dir is not null)
        {
            var hasBase = Directory.Exists(Path.Combine(dir.FullName, "game-base"));
            var hasTools = Directory.Exists(Path.Combine(dir.FullName, "tools"));
            if (hasBase && hasTools) return dir.FullName;
            dir = dir.Parent;
        }
        return null;
    }
}
