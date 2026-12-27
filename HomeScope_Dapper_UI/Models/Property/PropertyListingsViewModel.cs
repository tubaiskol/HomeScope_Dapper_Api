using HomeScope_Dapper_UI.DTOs.ProductDTOs;

namespace HomeScope_Dapper_UI.Models.Property
{
    public sealed class PropertyListingsViewModel
    {
        public IReadOnlyList<ResultProductDto> Items { get; init; } = [];
        public IReadOnlySet<int> FavoriteIds { get; init; } = new HashSet<int>();
        public IReadOnlyList<string> AvailableCategories { get; init; } = [];
        public IReadOnlyList<string> AvailableCities { get; init; } = [];

        public string? Query { get; init; }
        public string? Category { get; init; }
        public string? City { get; init; }
        public string? Type { get; init; }
        public bool DealsOnly { get; init; }
        public string Sort { get; init; } = "newest";

        public int CurrentPage { get; init; } = 1;
        public int PageSize { get; init; } = 9;
        public int TotalCount { get; init; }
        public int TotalPages => TotalCount == 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
        public int StartItem => TotalCount == 0 ? 0 : ((CurrentPage - 1) * PageSize) + 1;
        public int EndItem => Math.Min(CurrentPage * PageSize, TotalCount);

        public bool IsUnavailable { get; init; }
        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(Query)
            || !string.IsNullOrWhiteSpace(Category)
            || !string.IsNullOrWhiteSpace(City)
            || !string.IsNullOrWhiteSpace(Type)
            || DealsOnly;
    }
}
