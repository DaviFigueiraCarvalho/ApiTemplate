namespace ApiTemplate.Application.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Key { get; init; } = string.Empty;
    public string Issuer { get; init; } = "ApiTemplate";
    public string Audience { get; init; } = "ApiTemplate.Client";
    public int ExpirationMinutes { get; init; } = 120;
}
