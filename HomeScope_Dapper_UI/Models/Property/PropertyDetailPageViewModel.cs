using HomeScope_Dapper_UI.DTOs.ProductDTOs;
using HomeScope_Dapper_UI.Models.Contact;

namespace HomeScope_Dapper_UI.Models.Property
{
    public sealed class PropertyDetailPageViewModel
    {
        public required ResultProductDto Product { get; init; }
        public bool IsFavorite { get; init; }
        public IReadOnlySet<int> FavoriteIds { get; init; } = new HashSet<int>();
        public IReadOnlyList<ResultProductDto> SimilarListings { get; init; } = [];
        public ContactFormViewModel Inquiry { get; init; } = new();
    }
}
