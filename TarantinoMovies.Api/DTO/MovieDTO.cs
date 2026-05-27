namespace TarantinoMovies.Api.DTO
{
    public class MovieDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int Year { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public double Rating { get; set; }
        public string Director { get; set; } = string.Empty;
    }
}