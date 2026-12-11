using Microsoft.OpenApi;

namespace MoviesWeb.Server.ServiceExtensions
{
    public static class SwaggerExtension
    {
        public static IServiceCollection ConnectSwaggerWithAuth(
           this IServiceCollection service)
        {
            service.AddSwaggerGen(c =>
            {
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    In = ParameterLocation.Header,
                    Description = "Please enter valid token",
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", doc)] = []
                });
            }
            );

            return service;

        }
    }
}
