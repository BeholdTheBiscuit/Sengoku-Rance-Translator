namespace SengokuRanceTranslator;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Length >= 3 && args[0] == "--bulk-purpose")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-bulk-purpose.txt");
            File.WriteAllText(report, Selftest.BulkPurpose(ProjectPaths.Detect(), args[1], args[2]));
            return;
        }

        if (args.Length >= 3 && args[0] == "--set-purpose")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-set-purpose.txt");
            File.WriteAllText(report, Selftest.SetPurpose(ProjectPaths.Detect(), args[1], args[2]));
            return;
        }

        if (args.Length >= 3 && args[0] == "--set-notes")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-set-notes.txt");
            File.WriteAllText(report, Selftest.SetNotes(ProjectPaths.Detect(), args[1], args[2]));
            return;
        }

        if (args.Length >= 2 && args[0] == "--report-keys")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-report-keys.txt");
            File.WriteAllText(report, Selftest.ReportKeys(ProjectPaths.Detect(), args[1]));
            return;
        }

        if (args.Length >= 3 && args[0] == "--set-status")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-set-status.txt");
            File.WriteAllText(report, Selftest.SetStatus(ProjectPaths.Detect(), args[1], args[2]));
            return;
        }

        if (args.Length >= 1 && args[0] == "--purpose-counts")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-purpose-counts.txt");
            File.WriteAllText(report, Selftest.PurposeCounts(ProjectPaths.Detect()));
            return;
        }

        if (args.Length >= 2 && args[0] == "--list-status")
        {
            var report = Path.Combine(Path.GetTempPath(), $"sr-list-{args[1]}.txt");
            File.WriteAllText(report, Selftest.ListStatus(ProjectPaths.Detect(), args[1]));
            return;
        }

        if (args.Length >= 2 && args[0] == "--check-keys")
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-check-keys.txt");
            File.WriteAllText(report, Selftest.CheckKeys(ProjectPaths.Detect(), args[1]));
            return;
        }

        if (args.Contains("--build-catalog", StringComparer.OrdinalIgnoreCase))
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-build-catalog.txt");
            File.WriteAllText(report, Selftest.BuildReal(ProjectPaths.Detect()));
            return;
        }

        if (args.Contains("--catalog-selftest", StringComparer.OrdinalIgnoreCase))
        {
            var report = Path.Combine(Path.GetTempPath(), "sr-cat-selftest.txt");
            File.WriteAllText(report, Selftest.RunCatalog());
            return;
        }

        if (args.Contains("--selftest", StringComparer.OrdinalIgnoreCase))
        {
            // Builds the window without showing it: verifies GUI initialization.
            using var f = new MainForm();
            var report = Path.Combine(Path.GetTempPath(), "sr-selftest.txt");
            File.WriteAllText(report, "SELFTEST OK");
            return;
        }

        Application.Run(new MainForm());
    }
}