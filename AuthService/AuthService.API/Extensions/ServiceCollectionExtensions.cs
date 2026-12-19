using System.Text;
using AuthService.API.Middleware;
using AuthService.Application.Configuration;
using AuthService.Application.Constants;
using AuthService.Application.Commands.Handlers;
using AuthService.Application.Services;
using AuthService.Application.Validators;
using AuthService.Domain.Entities;
using AuthService.Application.Services;
using AuthService.Domain.Interfaces;
using AuthService.Infrastructure.Context;
using AuthService.Infrastructure.Extensions;
using AuthService.Infrastructure.Repositories;
using AuthService.Infrastructure.Services;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Behaviors;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AuthService.API.Extensions;

/// <summary>
/// Extension methods for configuring AuthService API services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Configures JWT settings and validates JWT key configuration.
    /// </summary>
    public static IServiceCollection AddJwtConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<JwtConfig>(configuration.GetSection(JwtConfig.SectionName));

        var jwtConfig = configuration.GetSection(JwtConfig.SectionName).Get<JwtConfig>()
            ?? throw new InvalidOperationException("JWT configuration is missing");

        var jwtKey = configuration["Authentication:JwtKey"] ?? jwtConfig.Key;
        if (string.IsNullOrEmpty(jwtKey))
            throw new InvalidOperationException("JWT signing key is not configured");

        if (Encoding.ASCII.GetByteCount(jwtKey) < 32)
            throw new InvalidOperationException("JWT signing key must be at least 256 bits (32 characters)");

        services.PostConfigure<JwtConfig>(config =>
        {
            if (string.IsNullOrEmpty(config.Key))
                config.Key = jwtKey;
        });

        return services;
    }

    public static IServiceCollection AddNotificationConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<NotificationConfig>(configuration.GetSection(NotificationConfig.SectionName));
        return services;
    }

    /// <summary>
    /// Adds Identity services with configured password and user options.
    /// </summary>
    public static IServiceCollection AddAuthIdentity(this IServiceCollection services)
    {
        services.AddIdentity<User, IdentityRole<int>>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<AuthDbContext>()
        .AddDefaultTokenProviders();

        return services;
    }

    /// <summary>
    /// Adds JWT Bearer authentication with token validation parameters.
    /// </summary>
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtConfig = configuration.GetSection(JwtConfig.SectionName).Get<JwtConfig>()
            ?? throw new InvalidOperationException("JWT configuration is missing");

        var jwtKey = configuration["Authentication:JwtKey"] ?? jwtConfig.Key
            ?? throw new InvalidOperationException("JWT signing key is not configured");

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.RequireHttpsMetadata = true;
            options.SaveToken = true;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtConfig.Issuer,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtKey)),
                ValidAudience = jwtConfig.Audience,
                ValidateAudience = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromMinutes(jwtConfig.ClockSkew),
                RoleClaimType = AuthConstants.RoleClaimName
            };
        });

        return services;
    }

    /// <summary>
    /// Adds authorization policies.
    /// </summary>
    public static IServiceCollection AddAuthAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy("AdminOnly", policy =>
                policy.RequireRole("Admin"));
        });

        return services;
    }

    /// <summary>
    /// Registers repositories and application services for auth/user management.
    /// </summary>
    public static IServiceCollection AddAuthServices(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IAuthTokenRepository, AuthTokenRepository>();
        services.AddScoped<IConfigurationRepository, ConfigurationRepository>();
        services.AddScoped<IOtpRepository, OtpRepository>();
        services.AddScoped<IPasswordResetRepository, PasswordResetRepository>();
        services.AddScoped<IUserVerificationRepository, UserVerificationRepository>();
        services.AddScoped<IUserAddressDetailsRepository, UserAddressDetailsRepository>();
        services.AddScoped<IUserContactMappingRepository, UserContactMappingRepository>();

        // Services
        services.AddTransient<ITokenService, TokenService>();
        services.AddTransient<IPasswordService, PasswordService>();
        services.AddTransient<ITenantResolutionService, TenantResolutionService>();

        services.AddHttpClient<INotificationSender, NotificationSender>();

        // TokenBlacklistService is Singleton for shared cache/state across all requests
        services.AddSingleton<ITokenBlacklistService, TokenBlacklistService>();

        services.AddHttpContextAccessor();

        return services;
    }

    /// <summary>
    /// Adds MediatR and FluentValidation services.
    /// </summary>
    public static IServiceCollection AddMediatRWithValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<LoginCommandValidator>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(LoginCommandHandler).Assembly);
        });

        services.AddSharedBehaviors();

        return services;
    }

    /// <summary>
    /// Adds Swagger/OpenAPI documentation with JWT Bearer security.
    /// </summary>
    public static IServiceCollection AddAuthSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Datum Auth Service API",
                Version = "v1",
                Description = "Authentication and identity management for Datum APIs"
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Adds CORS policy for Datum APIs.
    /// </summary>
    public static IServiceCollection AddAuthCors(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowDatumApis", policy =>
            {
                var allowedOrigins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
                if (allowedOrigins != null && allowedOrigins.Length > 0)
                {
                    policy.WithOrigins(allowedOrigins)
                        .AllowAnyMethod()
                        .AllowAnyHeader()
                        .AllowCredentials();
                }
            });
        });

        return services;
    }

    /// <summary>
    /// Adds all AuthService API layer services.
    /// </summary>
    public static IServiceCollection AddAuthApiLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMemoryCache();
        services.AddCorrelationIdTracking();
        services.AddAuthDbContext(configuration);

        services.AddJwtConfiguration(configuration);
        services.AddNotificationConfiguration(configuration);

        services.AddAuthIdentity();
        services.AddJwtAuthentication(configuration);
        services.AddAuthAuthorization();

        services.AddAuthServices();
        services.AddMediatRWithValidation();

        services.AddHealthChecks()
            .AddDbContextCheck<AuthDbContext>("database");
        services.AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
            });
        services.AddAuthSwagger();
        services.AddAuthCors(configuration);

        return services;
    }
}
