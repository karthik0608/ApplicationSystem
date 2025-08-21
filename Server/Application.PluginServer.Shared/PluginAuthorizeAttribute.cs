namespace Application.PluginServer.Shared;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
public class PluginAuthorizeAttribute(params string[] roles) : Attribute
{
    public string[] Roles { get; } = roles ?? [];

    public bool IsAuthorized(string[] userRoles)
    {
        // If no roles required → always allow
        return Roles.Length == 0 ||
               // Check if user has any of the required roles
               userRoles.Any(role => Roles.Contains(role, StringComparer.OrdinalIgnoreCase));
    }
}