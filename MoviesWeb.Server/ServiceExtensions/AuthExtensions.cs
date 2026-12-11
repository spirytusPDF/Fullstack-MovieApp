using Domain;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Repositories.Contexts;
using Repositories.RoleSeeding;
using Services;
using System.Security.Claims;
using System.Text;

namespace MoviesWeb.Server.ServiceExtensions
{
    public static class AuthExtensions
    {
        public static IServiceCollection AddIdentityAndJWT(
            this IServiceCollection service,
            IConfiguration configuration)
        {
            service.AddIdentityCore<User>(options =>
            {
                options.Password.RequireDigit = true;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(1);
            })
                .AddRoles<Role>()
                .AddEntityFrameworkStores<AppDbContext>()
                .AddSignInManager();

            service.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    RoleClaimType = ClaimTypes.Role,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!))
                };
            });

            service.AddAuthorization(option =>
            {
                option.AddPolicy("UserPolicy", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireRole("User");
                    policy.RequireClaim(ClaimTypes.NameIdentifier);
                });
                option.AddPolicy("PublishPolicy", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireRole("Admin", "Manager");
                    policy.RequireClaim(ClaimTypes.NameIdentifier);
                    policy.RequireClaim(AppPermissions.ClaimType, AppPermissions.PublishMovie);
                });
            });

            return service;
        }
    }
}
