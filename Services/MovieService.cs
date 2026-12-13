using AutoMapper;
using Domain;
using Microsoft.AspNet.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories.MovieRepo;
using Repositories.Queries;
using Services.DTOs.Movie;
using Services.Helpers;

namespace Services
{
    public class MovieService(IMovieRepository movieRepository, IMapper _mapper)
    {
        private readonly IMovieRepository _movieRepository = movieRepository;

        public async Task<Result> AddMovieAsync(MovieCreateDTO movieCreateDTO, bool publish = false)
        {
            var movie = _mapper.Map<Movie>(movieCreateDTO);
            movie.IsPublished = publish;
            await _movieRepository.AddMovieAsync(movie);
            var res = await _movieRepository.SaveChangesAsync();
            if (res) return new Result() { IsSucces = true };
            else return new Result() { IsSucces = false, Message = "Couldn't add a movie" };
        }

        public async Task<Result> PublishMovie(int id)
        {
            var movie = await _movieRepository.GetOneAsync(id);
            if (movie == null) return new Result() { IsSucces = false, Message = "Couldn't find movie" };
            if (movie.IsPublished) return new Result() { IsSucces = true };

            movie.IsPublished = true;
            var res = await _movieRepository.SaveChangesAsync();
            if (res) return new Result() { IsSucces = true };
            else return new Result() { IsSucces = false, Message = "Couldn't publish a movie" };
        }

        public async Task<Result> UpdateMovieAsync(UpdateMovieDTO movieUpdateDTO)
        {
            var movie = _mapper.Map<Movie>(movieUpdateDTO);
            await _movieRepository.UpdateMovieAsync(movie);
            var res = await _movieRepository.SaveChangesAsync();
            if (res) return new Result() { IsSucces = true };
            else return new Result() { IsSucces = false, Message = "Couldn't update a movie" };
        }

        public async Task<Result> DeleteMovie(int id)
        {
            var movie = await _movieRepository.GetOneAsync(id);
            if (movie == null) return new Result() { IsSucces = false, Message = "Couldn't find movie" };
            if (movie.Sessions == null || movie.Sessions.Count > 0) return new Result() { IsSucces = false, Message = "Movie has planned sessions" };
            await _movieRepository.DeleteMovie(movie);
            var res = await _movieRepository.SaveChangesAsync();
            if (res) return new Result() { IsSucces = true };
            else return new Result() { IsSucces = false, Message = "Couldn't delete a movie" };
        }


        public async Task<MovieResponseDTO?> GetMovieAsync(int id, PlanTier userTier)
        {
            var movie = await _movieRepository.GetOneAsync(id);
            if (movie is null) return null;

            if (userTier >= movie.RequiredPlanTier)
                return _mapper.Map<MovieResponseDTO>(movie);
            else return null;
        }

        public async Task<Tuple<List<MovieResponseDTO>, int>> GetMoviesAsync(MovieParamsDTO parameters, PlanTier maxTier = PlanTier.Premium)
        {
            var parametersOrg = _mapper.Map<MovieParameters>(parameters);
            if (parameters.Page == null || parameters.Page <= 0) parametersOrg.Page = 1;
            if (parameters.PageSize == null || parameters.PageSize <= 0) parametersOrg.PageSize = 10;
            if (string.IsNullOrEmpty(parametersOrg.Sort)) parametersOrg.Sort = string.Empty;

            if (parametersOrg.Key != null)
            {
                var moviesByKey = await _movieRepository.GetPagedMoviesAsync(x =>
                (EF.Functions.Like(x.Title, $"%{parametersOrg.Key}%") ||
                EF.Functions.Like(x.Genre, $"%{parametersOrg.Key}%") ||
                EF.Functions.Like(x.Description, $"%{parametersOrg.Key}%")) &&
                (!parametersOrg.IsPublished.HasValue || x.IsPublished == parametersOrg.IsPublished.Value) &&
                x.RequiredPlanTier<=maxTier,
                parametersOrg.Page, parametersOrg.PageSize, parametersOrg.Sort);

                return new(_mapper.Map<List<MovieResponseDTO>>(moviesByKey.Item1), moviesByKey.Item2);
            }

            var filter = await ExpressionFilterBuilder.BuildFilter<Movie, MovieParameters>(parametersOrg);
           
            var movies = await _movieRepository.GetPagedMoviesAsync(filter, parametersOrg.Page, parametersOrg.PageSize, parametersOrg.Sort);
            return new(_mapper.Map<List<MovieResponseDTO>>(movies.Item1), movies.Item2);
        }

    }
}
