using AutoMapper;
using Domain;
using Repositories.Queries;
using Services.DTOs.Movie;

namespace MoviesWeb.Server.MapperProfile
{
    public class MovieMapperProfileService : Profile
    {
        public MovieMapperProfileService()
        {
            CreateMap<Movie, MovieCreateDTO>().ReverseMap();
            CreateMap<Movie, UpdateMovieDTO>().ReverseMap();
            CreateMap<Movie, MovieResponseDTO>().ReverseMap();
            CreateMap<MovieParameters, MovieParamsDTO>().ReverseMap();

            CreateMap<TmdbMovieSummary, Movie>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.TmdbId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Overview))
                .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.VoteAverage))
                .ForMember(dest => dest.Genre, opt => opt.MapFrom(src => src.Genre ?? "Unknown"))
                .ForMember(dest => dest.PosterUrl, opt => opt.MapFrom(src =>
                string.IsNullOrEmpty(src.PosterPath) ? null : $"https://image.tmdb.org/t/p/w500{src.PosterPath}"))
                .ForMember(dest => dest.ReleaseYear, opt => opt.MapFrom(src =>
                !string.IsNullOrEmpty(src.ReleaseDate) && src.ReleaseDate.Length >= 4
                ? int.Parse(src.ReleaseDate.Substring(0, 4))
                : 0))
                .ForMember(dest => dest.Duration, opt => opt.MapFrom(_ => string.Empty));
        }
    }
}
