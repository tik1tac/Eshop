using Auth.Core.DTOs;
using Auth.Core.Exceptions;
using Auth.Core.Interfaces.Auth;
using Auth.Core.Model;

using Microsoft.AspNetCore.Identity;

namespace Auth.Core.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<UserEntity> _userManager;
    private readonly SignInManager<UserEntity> _signInManager;
    private readonly ITokenService _tokenService;

    public AuthService(UserManager<UserEntity> userManager,
                       SignInManager<UserEntity> signInManager,
                       ITokenService tokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
    }
    public async Task<AuthResponse> LoginAsync(LoginReq login)
    {
        var user = await _userManager.FindByEmailAsync(login.Email);
        if (user == null) throw new InvalidCredentialsException();

        var result = await _signInManager.CheckPasswordSignInAsync(user, login.Password, false);

        if (!result.Succeeded) throw new InvalidCredentialsException();

        var tokens = await _tokenService.GenerateTokensAsync(user);

        return new AuthResponse { AccessToken = tokens.AccessToken, RefreshToken = tokens.RefreshToken };
    }

    public async Task LogoutAsync(UserEntity user)
    {
        user.Token = "";
        await _userManager.UpdateAsync(user);
        await _signInManager.SignOutAsync();
    }


    public async Task<TokenPair> RefreshTokenAsync(string token)=> await _tokenService.RefreshTokensAsync(token);

    public async Task<AuthResponse> RegisterAsync(RegisterReq register)
    {
        var user = new UserEntity { UserName = register.User, Email = register.Email };

        var result = await _userManager.CreateAsync(user, register.Password);

        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

        await _userManager.AddToRoleAsync(user, "User");

        var tokens = await _tokenService.GenerateTokensAsync(user);

        return new AuthResponse { AccessToken = tokens.AccessToken, RefreshToken = tokens.RefreshToken };
    }
}
