using System.Diagnostics;

namespace SengokuRanceTranslator;

/// <summary>Runs alice.exe and captures its output.</summary>
public static class AliceRunner
{
    /// <summary>Runs alice.exe and captures stdout/stderr.</summary>
    public static async Task<(int Code, string Output)> RunAsync(string exe, IEnumerable<string> args)
    {
        var psi = new ProcessStartInfo(exe)
        {
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
        };
        foreach (var a in args) psi.ArgumentList.Add(a);

        using var p = Process.Start(psi)
            ?? throw new InvalidOperationException("Cannot start alice.exe.");

        var stdoutTask = p.StandardOutput.ReadToEndAsync();
        var stderrTask = p.StandardError.ReadToEndAsync();
        await p.WaitForExitAsync();
        var stdout = await stdoutTask;
        var stderr = await stderrTask;

        var output = stdout;
        if (!string.IsNullOrWhiteSpace(stderr))
            output += (output.Length > 0 ? "\n" : "") + "[stderr]\n" + stderr;

        return (p.ExitCode, output);
    }
}