using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.PluginServer.Authentication.Services;
using Microsoft.IdentityModel.Tokens;

namespace Application.PluginServer.Authentication;

public static class AuthenticationTokenValidator
{
    public static (string UserId, string[] Roles, bool Expired)? GetClaims(string bearerToken)
    {
        if (string.IsNullOrWhiteSpace(bearerToken))
            return null;

        var settings = TokenSettingsLoader.Load();

        // Remove Bearer prefix if present
        var token = bearerToken.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)
            ? bearerToken["Bearer ".Length..].Trim()
            : bearerToken;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(settings.SecretKey);

        try
        {
            var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = settings.Issuer,
                ValidateAudience = true,
                ValidAudience = settings.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(settings.ClockSkewSeconds)
            }, out var validatedToken);

            // Extract claims
            var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
            var roles = principal.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray();

            var jwtToken = (JwtSecurityToken)validatedToken;
            var expired = jwtToken.ValidTo < DateTime.UtcNow;

            return (userId, roles, expired);
        }
        catch
        {
            return null;
        }
    }
}