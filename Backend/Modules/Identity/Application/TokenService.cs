using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Backend.Modules.Identity.Domain;
using Microsoft.IdentityModel.Tokens;

namespace Backend.Modules.Identity.Application;

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAtUtc) IssueAccessToken(User user, Guid sessionId, DateTimeOffset now);
    string GenerateOpaqueToken();
    string HashToken(string rawToken);
    bool FixedTimeEquals(string? a, string? b);
}

public sealed class TokenService(IConfiguration configuration) : ITokenService
{
    private const int AccessTokenMinutes = 15;

    public (string Token, DateTimeOffset ExpiresAtUtc) IssueAccessToken(User user, Guid sessionId, DateTimeOffset now)
    {
        var secret = configuration["Jwt:Secret"] ?? "dev-only-selfgrid-super-secret-signing-key-32-bytes-minimum!";
        var issuer = configuration["Jwt:Issuer"] ?? "SelfGrid";
        var audience = configuration["Jwt:Audience"] ?? "SelfGrid.Web";

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = now.AddMinutes(AccessTokenMinutes);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim("sid", sessionId.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: now.UtcDateTime,
            expires: expires.UtcDateTime,
            signingCredentials: creds);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expires);
    }

    public string GenerateOpaqueToken() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

    public string HashToken(string rawToken)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(rawToken));
        return Convert.ToHexString(bytes);
    }

    public bool FixedTimeEquals(string? a, string? b)
    {
        if (a is null || b is null) return false;
        return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a), Encoding.UTF8.GetBytes(b));
    }
}
