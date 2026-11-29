using System.Diagnostics;
using Microsoft.Extensions.Logging;
using ShinyFileServe.Server.Desktop;

namespace ShinyFileServe.App.Services;

/// <summary>
/// Opens a folder in Finder, Explorer, or the Linux desktop's default file manager. Shell commands
/// for the same reason as <see cref="SystemBrowser"/>: the shared app library has no platform API
/// behind it, and each OS already has a command that does exactly this.
/// </summary>
public class FileManager(ILogger<FileManager> logger) : IFolderOpener
{
    public bool IsSupported => true;

    public bool Open(string path)
    {
        try
        {
            // An argument list rather than one string, so a path with spaces or quotes in it stays
            // one argument. Explorer is started directly: shell-executing a folder path would run
            // whatever the "open" verb is for folders, which is not always Explorer.
            var command = OperatingSystem.IsWindows() ? "explorer.exe"
                : OperatingSystem.IsMacOS() ? "open"
                : "xdg-open";

            var info = new ProcessStartInfo(command) { UseShellExecute = false };
            info.ArgumentList.Add(path);

            using var process = Process.Start(info);
            return process is not null;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not open {Path} in the file manager", path);
            return false;
        }
    }
}
