using Application.PluginServer.Shared;

namespace ApplicationSystem;

public class PluginApi : PluginBase
{
    protected override string Name => "PluginApi";

    [PluginAuthorize("User", "Admin")]
    public string Test(string input) => $"Echo: {input}";
}