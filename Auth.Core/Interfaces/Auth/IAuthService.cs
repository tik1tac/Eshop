using Auth.Core.DTOs;
using Auth.Core.Model;

namespace Auth.Core.Interfaces.Auth;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterReq register);
    Task<AuthResponse> LoginAsync(LoginReq login);
    Task<TokenPair> RefreshTokenAsync(string token);
    Task LogoutAsync(UserEntity user);
}
