using Microsoft.IdentityModel.Tokens;

namespace DiaryApi;

public sealed record JwtSettings(string Issuer, string Audience, SymmetricSecurityKey SigningKey, int ExpiresMinutes);
