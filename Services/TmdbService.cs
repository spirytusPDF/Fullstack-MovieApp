using AutoMapper;
using Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Repositories.MovieRepo;
using System.Net.Http.Json;

namespace Services
{
    public class TmdbService(IHttpClientFactory _factory
        , IMovieRepository _movieRepository, IMapper _mapper,
        ILogger<TmdbService> _logger)
    {
        public async Task<TmdbMovieListResponse> SearchMoviesAsync(string query, int page = 1)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                _logger.LogWarning("Query parameter was empty");
                return new TmdbMovieListResponse();
            }

            var client = _factory.CreateClient("TmdbClient");
            var encodedQuery = Uri.EscapeDataString(query);

            var response = await client.GetFromJsonAsync<TmdbMovieListResponse>(
                $"search/movie?query={encodedQuery}&page={page}");

            return response ?? new TmdbMovieListResponse();
        }

        public async Task<TmdbMovieSummary?> GetOneAsync(int tmdbId)
        {
            var client = _factory.CreateClient("TmdbClient");
            var response = await client.GetAsync($"movie/{tmdbId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("No tmdb movie found with specified id");
                return null;
            }
            var tmdbMovie = await response.Content.ReadFromJsonAsync<TmdbMovieSummary>();
            if (tmdbMovie == null)
            {
                _logger.LogError("No  tmdb movie found with specified id");
                return null;
            }

            return tmdbMovie;
        }
        public async Task<Result> AddTmdbSuggestion(int tmdbId, bool publish = false)
        {
            var existingMovie = await _movieRepository.GetByTmdbIdAsync(tmdbId);
            if (existingMovie != null)
            {
                _logger.LogInformation("tmdb Movie with this id already exists");
                return new Result()
                {
                    IsSucces = false,
                    Message = "Movie already exists"
                };
            }
            var client = _factory.CreateClient("TmdbClient");
            var response = await client.GetAsync($"movie/{tmdbId}");
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("No tmdb movie found with specified id");
                return new Result()
                {
                    IsSucces = false,
                    Message = "No tmdb movie found"
                };
            }
            var tmdbMovie = await response.Content.ReadFromJsonAsync<TmdbMovieSummary>();
            if (tmdbMovie == null)
            {
                _logger.LogError("No tmdb movie found with specified id");
                return new Result()
                {
                    IsSucces = false,
                    Message = "No tmdb movie found"
                };
            }
            var suggestion = _mapper.Map<Movie>(tmdbMovie);
            suggestion.IsPublished = publish;


            await _movieRepository.AddMovieAsync(suggestion);
            var res = await _movieRepository.SaveChangesAsync();
            if (res) return new Result() { IsSucces = true };
            else
            {
                _logger.LogError("Could't add tmdb a movie");
                return new Result() { IsSucces = false, Message = "Couldn't add a tmdb movie" };
            }
        }
    }
}
