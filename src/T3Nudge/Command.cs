using System.Diagnostics;
using System.Text;

namespace T3Nudge;

/// <summary>Finds and runs the command-line tools the user already has.</summary>
internal static class Command
{
    public sealed record Result(int ExitCode, string Output, string Error);

    /// <param name="places">Folders to look in before the ones on PATH.</param>
    public static string? Find(string name, params string[] places)
    {
        string[] names = OperatingSystem.IsWindows() ? [name + ".exe", name + ".cmd"] : [name];
        var path = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);
        return places.Concat(path)
            .Where(Path.IsPathFullyQualified)
            .SelectMany(folder => names.Select(file => Path.Combine(folder, file)))
            .FirstOrDefault(File.Exists);
    }

    /// <summary>Runs without a window. Cancelling stops the tool and anything it started.</summary>
    public static async Task<Result> RunAsync(
        string file, IEnumerable<string> arguments, string input, Action<ProcessStartInfo>? configure, CancellationToken cancel)
    {
        var utf8 = new UTF8Encoding(false);
        var start = new ProcessStartInfo(file)
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardInput = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardInputEncoding = utf8,
            StandardOutputEncoding = utf8,
            StandardErrorEncoding = utf8,
        };
        foreach (var argument in arguments)
        {
            start.ArgumentList.Add(argument);
        }

        configure?.Invoke(start);
        using var process = Process.Start(start) ?? throw new InvalidOperationException($"Could not start {file}");
        try
        {
            var output = process.StandardOutput.ReadToEndAsync(cancel);
            var error = process.StandardError.ReadToEndAsync(cancel);
            try
            {
                await process.StandardInput.WriteAsync(input.AsMemory(), cancel);
                process.StandardInput.Close();
            }
            catch (IOException)
            {
                // The tool stopped before reading it all. Its own message says why.
            }

            await process.WaitForExitAsync(cancel);
            return new(process.ExitCode, await output, await error);
        }
        catch (OperationCanceledException)
        {
            try
            {
                process.Kill(entireProcessTree: true);
            }
            catch (InvalidOperationException)
            {
                // Already finished.
            }

            throw;
        }
    }
}
