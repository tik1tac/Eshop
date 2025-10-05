using System.Text;

using Auth.Core.DTOs;
using Auth.Core.Interfaces.Auth;
using Auth.Core.Interfaces.User;
using Auth.Core.Model;
using Auth.Core.Services;
using Auth.Core.Services.Grpc;
using Auth.Infrastructure.Persistence;
using Auth.Infrastructure.Persistence.Repository;

using EShop.Shared.Logs;
using EShop.Shared.Metrics;
using EShop.Shared.Validation;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

using Serilog;

using static System.Net.Mime.MediaTypeNames;

namespace Auth.Infrastructure;

public static class DIAuth
{
    public static void AddAuth(this IServiceCollection services, IConfiguration config)
    {
        Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()                // подтянет CorrelationId из LogContext
    .Enrich.WithProperty("Service", "Auth.API")
    .WriteTo.Console()
    .CreateLogger();

        services.AddHttpClient("AuthClient", c =>
        {
            c.BaseAddress = new Uri(config["Services:Auth"]!);
        }).AddHttpMessageHandler<CorrelationIdHandler>();

        services.AddDbContext<AuthContext>(options =>
            options.UseNpgsql(config.GetConnectionString("AuthDb")));

        services.AddIdentity<UserEntity, IdentityRole<Guid>>(config =>
        {
            config.Password.RequiredLength = 4;
            config.Password.RequireNonAlphanumeric = false;
            config.Password.RequireDigit = true;
            config.Password.RequireUppercase = true;
            config.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZабвгдеёжзийклмнопрстучфшщхэюъьыАБВГДЕЁЖЗИКЛМНОПРСТУЧФШЩХЭЮЪЬЫ0123456789-._@+";
        })
            .AddEntityFrameworkStores<AuthContext>()
            .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(config.GetSection("JwtSettings"));
        var jwtSettings = config.GetSection("JwtSettings").Get<JwtSettings>();

        // Настраиваем JWT Bearer
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtSettings.Secret)) 
            };
        });

        services.AddSwagger();
        services.AddGrpc();
        services.AddScoped<OrderGrpcService>();
        services.AddScoped<EfMetricsInterceptor>();
        services.AddTransient<CorrelationIdHandler>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAddressRepository, AddressRepository>();
    }
    public static void AddSwagger(this IServiceCollection services)
    {

    }
}
