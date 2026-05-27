using System.Collections.Concurrent;
using TarantinoMovies.Api.Models;

namespace TarantinoMovies.Api.Repositories
{
    public class InMemoryMovieRepository : IMovieRepository
    {
        // ConcurrentDictionary ensures thread-safety across concurrent API requests
        private readonly ConcurrentDictionary<int, Movie> _movies = new();
        private int _nextId = 1;

        public InMemoryMovieRepository()
        {
            // Seed initial data
            SeedData(new Movie { Title = "Pulp Fiction", Year = 1994, Genre = "Crime", DurationMinutes = 154, Rating = 8.9 });
            SeedData(new Movie { Title = "Inglourious Basterds", Year = 2009, Genre = "War", DurationMinutes = 153, Rating = 8.3 });
            SeedData(new Movie { Title = "Kill Bill: Vol. 1", Year = 2003, Genre = "Action", DurationMinutes = 111, Rating = 8.2 });
        }

        private void SeedData(Movie movie)
        {
            movie.Id = _nextId++;
            _movies[movie.Id] = movie;
        }

        public Task<IEnumerable<Movie>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<Movie>>(_movies.Values.OrderBy(m => m.Id));
        }

        public Task<Movie?> GetByIdAsync(int id)
        {
            _movies.TryGetValue(id, out var movie);
            return Task.FromResult(movie);
        }

        public Task<Movie> AddAsync(Movie movie)
        {
            movie.Id = _nextId++;
            _movies[movie.Id] = movie;
            return Task.FromResult(movie);
        }

        public Task<Movie?> UpdateAsync(Movie movie)
        {
            if (!_movies.ContainsKey(movie.Id))
            {
                return Task.FromResult<Movie?>(null);
            }

            _movies[movie.Id] = movie;
            return Task.FromResult<Movie?>(movie);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var removed = _movies.TryRemove(id, out _);
            return Task.FromResult(removed);
        }
    }
}