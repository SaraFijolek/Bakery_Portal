namespace WebApplication2.Backery.Services.Services.Interfaces;

public interface IJwtTokenService
{
    (string Token, string Jti, DateTime ExpiresAt) CreateToken(string userId, IList<string> roles);

}
