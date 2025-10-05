using Auth.Core.DTOs;
using Auth.Core.Model;

namespace Auth.Core.Interfaces.Auth;

public interface ITokenService
{
    Task<TokenPair> GenerateTokensAsync(UserEntity user);
    Task<TokenPair> RefreshTokensAsync(string refreshToken);
}
