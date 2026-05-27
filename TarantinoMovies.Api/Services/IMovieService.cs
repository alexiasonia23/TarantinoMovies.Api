using TarantinoMovies.Api.DTO;

namespace TarantinoMovies.Api.Services
{
    public interface IMovieService
    {
        Task<IEnumerable<MovieDTO>> GetAllMoviesAsync();
        Task<MovieDTO?> GetMovieByIdAsync(int id);
        Task<MovieDTO> AddMovieAsync(MovieDTO movieDto);
        Task<MovieDTO?> UpdateMovieAsync(int id, MovieDTO movieDto);
        Task<bool> DeleteMovieAsync(int id);
    }
}