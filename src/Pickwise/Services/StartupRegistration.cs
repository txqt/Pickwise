using Microsoft.Win32;

namespace Pickwise.Services;

public static class StartupRegistration
{
    public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "Pickwise";

    public static string BuildCommand(string executablePath) => $"\"{executablePath}\"";

    public static string? ResolveExecutablePath()
    {
        var exe = Path.Combine(AppContext.BaseDirectory, "Pickwise.exe");
        return File.Exists(exe) ? exe : Environment.ProcessPath;
    }

    public static bool IsEnabled()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
            return key?.GetValue(ValueName) is string value && !string.IsNullOrWhiteSpace(value);
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            return false;
        }
    }

    public static bool TryApply(bool enabled, string? executablePath, Action<string, Exception>? onError = null)
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        try
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunKeyPath, writable: true);
            if (key is null)
            {
                return false;
            }

            if (enabled)
            {
                if (string.IsNullOrWhiteSpace(executablePath))
                {
                    return false;
                }

                key.SetValue(ValueName, BuildCommand(executablePath));
            }
            else
            {
                key.DeleteValue(ValueName, throwOnMissingValue: false);
            }

            return true;
        }
        catch (Exception exception) when (exception is UnauthorizedAccessException or System.Security.SecurityException or IOException)
        {
            onError?.Invoke("Start with Windows update failed", exception);
            return false;
        }
    }
}

public interface IStartupRegistration
{
    bool IsEnabled();
    bool TryApply(bool enabled, string? executablePath, Action<string, Exception>? onError = null);
    string? ResolveExecutablePath();
}

public sealed class WindowsStartupRegistration : IStartupRegistration
{
    public bool IsEnabled() => StartupRegistration.IsEnabled();

    public bool TryApply(bool enabled, string? executablePath, Action<string, Exception>? onError = null) =>
        StartupRegistration.TryApply(enabled, executablePath, onError);

    public string? ResolveExecutablePath() => StartupRegistration.ResolveExecutablePath();
}
