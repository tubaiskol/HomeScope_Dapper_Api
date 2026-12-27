using HomeScope_Dapper_UI.DTOs.AuthDTOs;
using HomeScope_Dapper_UI.DTOs.ProductDTOs;

namespace HomeScope_Dapper_UI.Models.Profile
{
    public sealed class ProfilePageViewModel
    {
        public required AccountProfileDto Profile { get; init; }
        public IReadOnlyList<ResultProductDto> SavedProperties { get; init; } = [];
        public bool FavoritesUnavailable { get; init; }
    }
}
