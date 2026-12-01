namespace Api.Security;

public record JwtSettings(string SigningKey, string Issuer, string Audience);
