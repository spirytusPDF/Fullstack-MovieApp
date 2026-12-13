namespace Domain
{
    public enum PlanTier
    {
        Free = 0,
        Standard = 1,
        Premium = 2
    }
    public class Movie
    {
        public int Id { get; set; }
        public int? TmdbId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Genre { get; set; }
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public string? Duration { get; set; }
        public string? PosterUrl { get; set; }
        public string? MovieUrl { get; set; }

        public bool IsPublished { get; set; } = true;


        public List<MovieComment>? MovieComments { get; set; }
        public List<MovieSession>? Sessions { get; set; }
        public PlanTier RequiredPlanTier { get; set; } = PlanTier.Free;

    }
}
