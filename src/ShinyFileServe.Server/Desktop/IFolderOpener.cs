namespace ShinyFileServe.Server.Desktop;

/// <summary>
/// Shows a folder in the machine's file manager - Finder, Explorer, or whatever the Linux desktop
/// has set as its default. The desktop app supplies it. A server with no desktop behind it, like the
/// headless build or a container, has nowhere to show anything, so it gets <see cref="NoFolderOpener"/>.
/// </summary>
public interface IFolderOpener
{
    /// <summary>False when this host has no file manager to open anything in.</summary>
    bool IsSupported { get; }

    /// <summary>Opens the folder. Never throws: false means the file manager could not be started.</summary>
    bool Open(string path);
}

/// <summary>For a host with no desktop - tests, the headless server, a container.</summary>
public class NoFolderOpener : IFolderOpener
{
    public bool IsSupported => false;
    public bool Open(string path) => false;
}
