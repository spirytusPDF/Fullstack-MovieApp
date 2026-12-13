using Domain;

namespace MoviesWeb.Server.Contracts.Movie
{
    public class AddMovieContract
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public string Duration { get; set; }
        public string? PosterUrl { get; set; }
        public string? MovieUrl { get; set; }
        public PlanTier RequiredPlanTier { get; set; } = PlanTier.Free;
    }
}
