using Application.PluginServer.Shared;

namespace Application.PluginServer.Services;

using System.Reflection;
using System.Runtime.Loader;
using System.Collections.Concurrent;

public class PluginLoader
{
    private readonly ConcurrentDictionary<string, (IPluginService Service, AssemblyLoadContext ALC)> _plugins = new();

    public IReadOnlyDictionary<string, IPluginService> Plugins =>
        _plugins.ToDictionary(k => k.Key, v => v.Value.Service);

    public void LoadOrReload(string dllPath)
    {
        try
        {
            if (!File.Exists(dllPath)) return;

            var alc = new AssemblyLoadContext(Path.GetFileNameWithoutExtension(dllPath), isCollectible: true);

            using var stream = File.OpenRead(dllPath);
            var asm = alc.LoadFromStream(stream); // prevents file lock

            var pluginTypes = asm.GetTypes().Where(t =>
                typeof(IPluginService).IsAssignableFrom(t) &&
                !t.IsInterface &&
                !t.IsAbstract);

            foreach (var type in pluginTypes)
            {
                var plugin = (IPluginService)Activator.CreateInstance(type)!;

                // If plugin already exists, unload old version
                if (_plugins.TryGetValue(type.Name, out var old))
                {
                    _plugins.TryRemove(type.Name, out _);
                    old.ALC.Unload();
                    Console.WriteLine($"[PLUGIN UNLOADED] {type.FullName}");
                }

                _plugins[type.Name] = (plugin, alc);
                Console.WriteLine($"[PLUGIN LOADED/UPDATED] {type.FullName}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[PLUGIN ERROR] {dllPath} => {ex.Message}");
        }
    }

    public void Unload(string dllPath)
    {
        var fileName = Path.GetFileNameWithoutExtension(dllPath);

        var keysToRemove = _plugins.Keys
            .Where(k => k.Contains(fileName, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var key in keysToRemove)
        {
            if (_plugins.TryRemove(key, out var old))
            {
                old.ALC.Unload();
                Console.WriteLine($"[PLUGIN UNLOADED] {key}");
            }
        }
    }
}
