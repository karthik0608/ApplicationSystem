namespace Application.PluginServer.Authentication.Model;

public class TokenSettings
{
    public string Issuer { get; set; } = "";
    public string Audience { get; set; } = "";
    public string SecretKey { get; set; } = "";
    public int ClockSkewSeconds { get; set; } = 0;
}
