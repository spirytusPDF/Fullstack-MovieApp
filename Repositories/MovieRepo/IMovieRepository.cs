using Domain;
using System.Linq.Expressions;

namespace Repositories.MovieRepo
{
    public interface IMovieRepository
    {

        public Task<Movie?> GetOneAsync(int id);
        public Task<Tuple<List<Movie>, int>> GetPagedMoviesAsync(Expression<Func<Movie, bool>> predicate, int page, int size, string sort);
        public Task<Movie?> GetByTmdbIdAsync(int tmdbId);

        public Task AddMovieAsync(Movie movie);
        public Task UpdateMovieAsync(Movie movie);
        public Task DeleteMovie(Movie movie);
        public Task<bool> SaveChangesAsync();

    }
}
