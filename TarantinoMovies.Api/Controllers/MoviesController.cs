using Microsoft.AspNetCore.Mvc;
using TarantinoMovies.Api.DTO;
using TarantinoMovies.Api.Services;

namespace TarantinoMovies.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMovies()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(movies);
        }

        // GET: api/movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDTO>> GetMovie(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);
            if (movie == null)
            {
                return NotFound(new { message = $"Movie with ID {id} not found." });
            }
            return Ok(movie);
        }

        [HttpPost]
        public async Task<ActionResult<MovieDTO>> AddMovie([FromBody] MovieDTO movieDto)
        {
            if (movieDto == null)
                return BadRequest(new { message = "Invalid movie data." });

            var createdMovie = await _movieService.AddMovieAsync(movieDto);

            // Returns a 201 Created status code along with the URL to fetch the newly created movie
            return CreatedAtAction(nameof(GetMovie), new { id = createdMovie.Id }, createdMovie);
        }

        // PUT: api/movies/5 (Matches: updateMovie(movie))
        [HttpPut("{id}")]
        public async Task<ActionResult<MovieDTO>> UpdateMovie(int id, [FromBody] MovieDTO movieDto)
        {
            if (movieDto == null)
                return BadRequest(new { message = "Invalid movie data." });

            var updatedMovie = await _movieService.UpdateMovieAsync(id, movieDto);
            if (updatedMovie == null)
                return NotFound(new { message = $"Movie with ID {id} not found to update." });

            return Ok(updatedMovie);
        }

        // DELETE: api/movies/5 (Matches: deleteMovie(id))
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMovie(int id)
        {
            var deleted = await _movieService.DeleteMovieAsync(id);
            if (!deleted)
                return NotFound(new { message = $"Movie with ID {id} not found to delete." });

            return NoContent(); // Returns 204 No Content, matching Observable<void> on your frontend
        }
    }
}