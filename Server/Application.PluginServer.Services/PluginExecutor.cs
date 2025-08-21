using System.Collections.Concurrent;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Application.PluginServer.Authentication;
using Application.PluginServer.Shared;
using Microsoft.AspNetCore.Http;
using ProtoBuf.Grpc;

namespace Application.PluginServer.Services;

public class PluginExecutor(PluginLoader loader, IHttpContextAccessor httpContextAccessor) : IPluginExecutor
{
    public async Task<ExecuteResponse> ExecuteService(ExecuteRequest request, CallContext context = default)
    {
        // 1️⃣ Parse UserContext (deserialize JSON string to UserContextModel)
        var userToken = request.UserContext;
        UserContext? userContext = null;
        
        // 2. If not provided, fallback to HTTP/2 metadata
        if (string.IsNullOrWhiteSpace(userToken))
        {
            userToken = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].FirstOrDefault();

            // Strip "Bearer " if present
            if (!string.IsNullOrEmpty(userToken) && userToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                userToken = userToken["Bearer ".Length..].Trim();
            }
        }
        else
        {
            try
            {
                var json = request.UserContext.Trim().StartsWith($"{{") ? request.UserContext : // plain JSON
                    // assume Base64
                    Encoding.UTF8.GetString(Convert.FromBase64String(request.UserContext));
                userContext = JsonSerializer.Deserialize<UserContext>(json);
                userToken = userContext?.GatewayToken;
            }
            catch
            {
                return new ExecuteResponse
                {
                    IsSuccess = false,
                    ErrorMessage = "❌ Invalid UserContext encoding",
                    Id = request.Id,
                    Data = ""
                };
            }
        }
        
        if (userContext == null || string.IsNullOrWhiteSpace(userToken))
        {
            return new ExecuteResponse
            {
                IsSuccess = false,
                ErrorMessage = "❌ Missing or invalid user context",
                Id = request.Id,
                Data = ""
            };
        }    
        
        // 2️⃣ Token validation
        var claims = AuthenticationTokenValidator.GetClaims(userToken);
        if (claims == null || claims.Value.Expired)
        {
            return new ExecuteResponse
            {
                IsSuccess = false,
                ErrorMessage = "❌ Invalid or expired bearer token.",
                Id = request.Id,
                Data = ""
            };
        }

        // 3️⃣ Lookup service
        if (!loader.Plugins.TryGetValue(request.ServiceName, out var service))
        {
            return new ExecuteResponse
            {
                IsSuccess = false,
                ErrorMessage = $"❌ Service '{request.ServiceName}' not found." ,
                Id = request.Id,
                Data = ""
            };
        }

        // 4️⃣ Execute plugin // Call plugin (PluginBase will enforce per-method authorization)
        var result = await service.Execute(request);
        return result;
    }
}