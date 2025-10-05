using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

using Auth.Core.DTOs;
using Auth.Core.Interfaces.Auth;
using Auth.Core.Model;
using Auth.Infrastructure.Persistence;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Auth.Infrastructure;

public class TokenService : ITokenService
{
    private readonly UserManager<UserEntity> _userManager;
    private readonly AuthContext _dbContext;
    private readonly JwtSettings _jwtSettings;

    public TokenService(UserManager<UserEntity> userManager,
                        AuthContext dbContext,
                        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _dbContext = dbContext;
        _jwtSettings = jwtSettings.Value;
    }
    public async Task<TokenPair> GenerateTokensAsync(UserEntity user)
    {
        // --- Генерация access token ---
        var roles = await _userManager.GetRolesAsync(user);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Email,Convert.ToString(user.Id)),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.UserName)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenLifetimeMinutes),
            signingCredentials: creds
        );

        var accessToken = new JwtSecurityTokenHandler().WriteToken(token);

        // --- Генерация refresh token ---
        var refreshToken = Guid.NewGuid().ToString();
        var refreshEntity = new UserEntity
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Token = refreshToken,
            ExpiryDate = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenLifetimeDays),
            IsRevoked = false
        };

        _dbContext.Users.Update(refreshEntity);
        await _dbContext.SaveChangesAsync();

        return new TokenPair(accessToken, refreshToken);
    }

    public async Task<TokenPair> RefreshTokensAsync(string refreshToken)
    {
        var storedToken = await _dbContext.Users.FirstOrDefaultAsync(t => t.Token == refreshToken);

        if (storedToken == null || storedToken.IsRevoked || storedToken.ExpiryDate < DateTime.UtcNow)
            throw new SecurityTokenException("Invalid refresh token");

        // аннулируем старый токен (чтобы нельзя было reuse)
        storedToken.IsRevoked = true;
        await _dbContext.SaveChangesAsync();

        // создаём новую пару
        return await GenerateTokensAsync(storedToken);
    }
}
