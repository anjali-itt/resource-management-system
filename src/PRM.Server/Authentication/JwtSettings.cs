namespace PRM.Server.Authentication;

public sealed class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "PRM.Server";
    public string Audience { get; init; } = "PRM.Client";
    public string SigningKey { get; init; } = string.Empty;
    public int ExpiryMinutes { get; init; } = 480;
}
