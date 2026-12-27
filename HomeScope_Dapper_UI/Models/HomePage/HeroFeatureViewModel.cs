namespace HomeScope_Dapper_UI.Models.HomePage
{
    public sealed class HeroFeatureViewModel
    {
        public IReadOnlyList<string> Categories { get; init; } = [];
        public IReadOnlyList<string> Cities { get; init; } = [];
        public IReadOnlyList<string> TopCategories { get; init; } = [];
        public int TotalListings { get; init; }
        public int CityCount { get; init; }
        public int CategoryCount { get; init; }
        public int DealsCount { get; init; }
    }
}
