namespace HomeScope_Dapper_UI.Models.Property
{
    public sealed record FavoriteButtonViewModel(
        int ProductId,
        string Title,
        bool IsFavorite,
        bool ShowLabel = false);
}
