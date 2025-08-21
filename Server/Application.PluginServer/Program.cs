using Application.PluginServer.Services;
using Application.PluginServer.Shared;
using ProtoBuf.Grpc.Server;

var builder = WebApplication.CreateBuilder(args);

// Enable protobuf-net.Grpc
builder.Services.AddCodeFirstGrpc();

// Allow services to access HttpContext
builder.Services.AddHttpContextAccessor();

// Plugin loader stays singleton (shared across host)
var pluginLoader = new PluginLoader();
foreach (var dll in Directory.GetFiles(AppContext.BaseDirectory, "*.Plugin.dll"))
{
    pluginLoader.LoadOrReload(dll);
}

var watcher = new FileSystemWatcher(AppContext.BaseDirectory, "*.Plugin.dll")
{
    EnableRaisingEvents = true,
    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName
};
watcher.Created += (_, e) => pluginLoader.LoadOrReload(e.FullPath);
watcher.Changed += (_, e) => pluginLoader.LoadOrReload(e.FullPath);
watcher.Deleted += (_, e) => pluginLoader.Unload(e.FullPath);

// Register dependencies
builder.Services.AddSingleton(pluginLoader);

// Scoped: new executor per request
builder.Services.AddScoped<IPluginExecutor, PluginExecutor>();

var app = builder.Build();

app.MapGrpcService<PluginExecutor>();
app.MapGet("/", () => "✅ Plugin gRPC Host running with Scoped Executor");

app.Run();