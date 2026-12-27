using HomeScope_Dapper_UI.DTOs.ProductDTOs;

namespace HomeScope_Dapper_UI.Models.Property
{
    public sealed class FavoritesPageViewModel
    {
        public List<ResultProductDto> Items { get; init; } = [];
        public int TotalCount { get; init; }
        public int SaleCount { get; init; }
        public int RentCount { get; init; }
        public string? ActiveType { get; init; }
        public bool IsUnavailable { get; init; }
        public string? ErrorMessage { get; init; }
    }
}
