using System.Reflection;
using Application.PluginServer.Authentication;

namespace Application.PluginServer.Shared;

public abstract class PluginBase
{
    protected abstract string Name { get; }

    public async Task<ExecuteResponse> Execute(ExecuteRequest request)
    {
        // Find method in derived plugin
        var method = GetType().GetMethod(request.Operation, 
            BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

        if (method == null)
        {
            return new ExecuteResponse
            {
                Id = request.Id,
                IsSuccess = false,
                ErrorMessage = $"❌ Operation '{request.Operation}' not found in {Name}.",
                Data = ""
            };
        }

        // Role-based authorization
        var authorizeAttrs = method.GetCustomAttributes<PluginAuthorizeAttribute>();
        var pluginAuthorizeAttributes = authorizeAttrs as PluginAuthorizeAttribute[] ?? authorizeAttrs.ToArray();
        if (pluginAuthorizeAttributes.Length != 0)
        {
            var requiredRoles = pluginAuthorizeAttributes.SelectMany(a => a.Roles).Distinct().ToArray();
            var tokenClaims = AuthenticationTokenValidator.GetClaims(request.UserContext ?? "");
            
            if (tokenClaims == null || !tokenClaims.Value.Roles.Intersect(requiredRoles).Any())
            {
                return new ExecuteResponse
                {
                    Id = request.Id,
                    IsSuccess = false,
                    ErrorMessage = "❌ Access denied. Missing required role(s).",
                    Data = ""
                };
            }
        }

        // Execute method
        var result = method.Invoke(this, [request.Data])?.ToString() ?? "";

        return await Task.FromResult(new ExecuteResponse
        {
            Id = request.Id,
            IsSuccess = true,
            ErrorMessage = "",
            Data = result
        });
    }
}