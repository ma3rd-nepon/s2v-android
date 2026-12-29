using System.IO;
using Microsoft.Win32;
using S2V.Core.Interfaces;

namespace S2V.Platform.Desktop;

/// <summary>Desktop Steam root discovery, including the Windows registry and Linux/macOS locations.</summary>
public sealed class DesktopSteamPathLocator : ISteamPathLocator
{
    public string? FindSteamPath()
    {
        try
        {
            if (OperatingSystem.IsWindows())
            {
                return GetRegistryPath(Registry.CurrentUser, "SOFTWARE\\Valve\\Steam", "SteamPath")
                    ?? GetRegistryPath(Registry.LocalMachine, "SOFTWARE\\WOW6432Node\\Valve\\Steam", "InstallPath")
                    ?? GetRegistryPath(Registry.LocalMachine, "SOFTWARE\\Valve\\Steam", "InstallPath")
                    ?? FindSteamPathUnderWine();
            }
            else if (OperatingSystem.IsLinux())
            {
                var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                var dataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME") is { Length: > 0 } xdgDataHome
                    ? xdgDataHome
                    : Path.Join(home, ".local", "share");

                return FindSteamRoot([.. GetSteamLinks(home), .. GetSteamFolders(home, dataHome)]);
            }
            else if (OperatingSystem.IsMacOS())
            {
                var home = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                return Path.Join(home, "Steam");
            }
        }
        catch
        {
        }

        return null;
    }

    private static string[] GetSteamFolders(string home, string dataHome)
    {
        return
        [
            Path.Join(dataHome, "Steam"),
            Path.Join(home, ".steam", "debian-installation"),
            Path.Join(home, ".var", "app", "com.valvesoftware.Steam", ".local", "share", "Steam"),
            Path.Join(home, "snap", "steam", "common", ".local", "share", "Steam"),
        ];
    }

    private static string[] GetSteamLinks(string home)
    {
        return
        [
            Path.Join(home, ".steam", "root"),
            Path.Join(home, ".steam", "steam"),
        ];
    }

    private static string? FindSteamRoot(string[] paths)
    {
        return paths.FirstOrDefault(static path => Directory.Exists(Path.Join(path, "appcache")));
    }

    private static string? GetWineHome()
    {
        const string NtPrefix = @"\??\";

        var home = Environment.GetEnvironmentVariable("WINEHOMEDIR");

        if (home == null || !home.StartsWith(NtPrefix, StringComparison.Ordinal))
        {
            return null;
        }

        return home[NtPrefix.Length..];
    }

    private static string? FindSteamPathUnderWine()
    {
        var home = GetWineHome();

        if (home == null)
        {
            return null;
        }

        var dataHome = Path.Join(home, ".local", "share");

        string[] paths =
        [
            .. GetSteamLinks(home),
            .. GetSteamFolders(home, dataHome),
            Path.Join(home, "Library", "Application Support", "Steam"),
        ];

        return FindSteamRoot(paths);
    }

    private static string? GetRegistryPath(RegistryKey root, string keyName, string valueName)
    {
        using var key = root.OpenSubKey(keyName);

        return key?.GetValue(valueName) is string { Length: > 0 } path ? path : null;
    }
}
