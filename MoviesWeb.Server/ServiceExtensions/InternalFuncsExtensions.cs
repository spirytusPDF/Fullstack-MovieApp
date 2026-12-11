using FluentValidation;
using MoviesWeb.Server.Contracts.Validators.CommentValidators;
using MoviesWeb.Server.Contracts.Validators.MovieValidators;
using MoviesWeb.Server.Contracts.Validators.SessionValidator;
using MoviesWeb.Server.Contracts.Validators.UserValidators;
using MoviesWeb.Server.MapperProfile;
using Services.MapperProfile;

namespace MoviesWeb.Server.ServiceExtensions
{
    public static class InternalFuncsExtensions
    {
        public static IServiceCollection AddAllValidators(
           this IServiceCollection service)
        {
            service.AddValidatorsFromAssemblyContaining<AddCommentValidator>();
            service.AddValidatorsFromAssemblyContaining<MovieAddValidator>();
            service.AddValidatorsFromAssemblyContaining<UpdateMovieValidator>();
            service.AddValidatorsFromAssemblyContaining<UserLoginValidator>();
            service.AddValidatorsFromAssemblyContaining<UserRegisterValidator>();
            service.AddValidatorsFromAssemblyContaining<MovieParamsValidator>();
            service.AddValidatorsFromAssemblyContaining<SessionUpdateValidator>();
            service.AddValidatorsFromAssemblyContaining<SessionCreateValidator>();
            service.AddValidatorsFromAssemblyContaining<SessionParamsValidator>();
            service.AddValidatorsFromAssemblyContaining<UserUpdateValidator>();
            service.AddValidatorsFromAssemblyContaining<UserParamsValidation>();
            service.AddValidatorsFromAssemblyContaining<UpdatePasswordValidation>();
            service.AddValidatorsFromAssemblyContaining<RefreshTokenRequestValidator>();
            return service;
        }

        public static IServiceCollection SetUpMapper(this IServiceCollection service)
        {
            service.AddAutoMapper(opt =>
            {
                opt.AddProfile<CommentMapperProfile>();
                opt.AddProfile<MovieMapperProfile>();
                opt.AddProfile<UserMapperProfile>();
                opt.AddProfile<SessionsMapperProfile>();

                opt.AddProfile<CommentMapperProfileService>();
                opt.AddProfile<MovieMapperProfileService>();
                opt.AddProfile<UserMapperProfileService>();
                opt.AddProfile<SessionMapperProfileService>();



            });

            return service;
        }
    }
}
