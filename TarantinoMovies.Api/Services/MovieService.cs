using TarantinoMovies.Api.Repositories;
using TarantinoMovies.Api.DTO;
using TarantinoMovies.Api.Models;

namespace TarantinoMovies.Api.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _repository;

        public MovieService(IMovieRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<MovieDTO>> GetAllMoviesAsync()
        {
            var movies = await _repository.GetAllAsync();
            return movies.Select(m => new MovieDTO
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                DurationMinutes = m.DurationMinutes,
                Rating = m.Rating,
                Director = m.Director
            });
        }

        public async Task<MovieDTO?> GetMovieByIdAsync(int id)
        {
            var movie = await _repository.GetByIdAsync(id);
            if (movie == null) return null;

            return MapToDto(movie);
        }

        public async Task<MovieDTO> AddMovieAsync(MovieDTO movieDto)
        {
            var movie = new Movie
            {
                Title = movieDto.Title,
                Year = movieDto.Year,
                Genre = movieDto.Genre,
                DurationMinutes = movieDto.DurationMinutes,
                Rating = movieDto.Rating,
                Director = string.IsNullOrWhiteSpace(movieDto.Director) ? "Quentin Tarantino" : movieDto.Director
            };

            var savedMovie = await _repository.AddAsync(movie);
            return MapToDto(savedMovie);
        }

        public async Task<MovieDTO?> UpdateMovieAsync(int id, MovieDTO movieDto)
        {
            var movie = new Movie
            {
                Id = id,
                Title = movieDto.Title,
                Year = movieDto.Year,
                Genre = movieDto.Genre,
                DurationMinutes = movieDto.DurationMinutes,
                Rating = movieDto.Rating,
                Director = movieDto.Director
            };

            var updatedMovie = await _repository.UpdateAsync(movie);
            if (updatedMovie == null) return null;

            return MapToDto(updatedMovie);
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        private static MovieDTO MapToDto(Movie movie) => new()
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            DurationMinutes = movie.DurationMinutes,
            Rating = movie.Rating,
            Director = movie.Director
        };
    }
}
