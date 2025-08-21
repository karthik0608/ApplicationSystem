using System.Text.Json;
using Application.PluginServer.Authentication.Model;

namespace Application.PluginServer.Authentication.Services;

public static class TokenSettingsLoader
{
    private static readonly object _lock = new();
    private static TokenSettings? _settings;
    private static FileSystemWatcher? _watcher;

    private const string ConfigFile = "tokensetting.config"; // path relative to exe

    public static TokenSettings Load()
    {
        if (_settings == null)
        {
            LoadInternal();

            // 🔹 Setup watcher once
            _watcher = new FileSystemWatcher(Path.GetDirectoryName(Path.GetFullPath(ConfigFile)) ?? ".")
            {
                Filter = Path.GetFileName(ConfigFile),
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size
            };

            _watcher.Changed += (_, __) => Reload();
            _watcher.EnableRaisingEvents = true;
        }

        return _settings!;
    }

    private static void LoadInternal()
    {
        lock (_lock)
        {
            var json = File.ReadAllText(ConfigFile);
            _settings = JsonSerializer.Deserialize<TokenSettings>(json)
                        ?? throw new InvalidOperationException("Invalid tokensetting.config");
            Console.WriteLine($"[TokenSettingsLoader] Loaded settings from {ConfigFile}");
        }
    }

    private static void Reload()
    {
        try
        {
            // Wait briefly to avoid "file in use" exception
            System.Threading.Thread.Sleep(200);
            LoadInternal();
            Console.WriteLine("[TokenSettingsLoader] Reloaded due to config change.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[TokenSettingsLoader] Reload failed: {ex.Message}");
        }
    }
}
