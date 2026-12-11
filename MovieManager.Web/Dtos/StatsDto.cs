namespace MovieManager.Web.Dtos
{
    /// <summary>Numbers shown on the dashboard.</summary>
    public class StatsDto
    {
        public int MovieCount { get; set; }
        public int ActorCount { get; set; }
        public int CharacterCount { get; set; }
        public decimal TotalBudget { get; set; }
        public decimal TotalGross { get; set; }
        public double AverageRating { get; set; }
        public List<MovieDto> TopProfitable { get; set; } = new();
        public List<MovieDto> BiggestLosses { get; set; } = new();
        public List<CharacterDto> HighestPaidRoles { get; set; } = new();
        public List<GenreSlice> GenreBreakdown { get; set; } = new();
    }

    public class GenreSlice
    {
        public string Genre { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
