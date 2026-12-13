using Repositories.CommentsRepo;
using Repositories.MovieRepo;
using Repositories.PlanRepo;
using Repositories.RefreshTokenRepo;
using Repositories.SessionsRepo;
using Services;
using Services.Helpers;
using System.Net.Http.Headers;

namespace MoviesWeb.Server.ServiceExtensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection service)
        {
            service.AddTransient<IMovieRepository, MovieRepository>();
            service.AddTransient<ICommentsRepository, CommentRepository>();
            service.AddTransient<ISessionsRepository, SessionsRepository>();
            service.AddTransient<IRefreshTokenRepository, RefreshTokenRepository>();
            service.AddTransient<IPlanRepository, PlanRepository>();

            service.AddTransient<MovieService>();
            service.AddTransient<IdentityAuthService>();
            service.AddTransient<CommentService>();
            service.AddTransient<SessionsService>();
            service.AddScoped<IJwtTokenService, JwtTokenGenerator>();
            service.AddTransient<UserService>();
            service.AddTransient<TmdbService>();
            service.AddTransient<PlanService>();

            service.AddHostedService<TokenCleanupService>();


            return service;
        }

        public static IServiceCollection AddExternalClients(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddHttpClient("TmdbClient", client =>
            {
                client.BaseAddress = new Uri("https://api.themoviedb.org/3/");
                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                var token = configuration["Tmdb:BearerToken"];
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            });

            return services;
        }
    }
}
