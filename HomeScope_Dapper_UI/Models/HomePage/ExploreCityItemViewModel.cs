namespace HomeScope_Dapper_UI.Models.HomePage
{
    public sealed class ExploreCityItemViewModel
    {
        public int LocationId { get; init; }
        public string CityName { get; init; } = string.Empty;
        public string ImageUrl { get; init; } = string.Empty;
        public int ListingCount { get; init; }
    }
}
