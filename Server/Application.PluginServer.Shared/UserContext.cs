namespace Application.PluginServer.Shared;

public class UserContext
{
    public string GatewayToken { get; set; } = string.Empty; // JWT Bearer token
    public string UserId { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();
}