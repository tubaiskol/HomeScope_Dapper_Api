namespace HomeScope_Dapper_UI.Models;

public sealed record PanelListingSummaryViewModel(
    string Title, string? Category, string? City, string? District,
    DateTime? AdvertDate, int? DisplayId = null, bool? DealOfTheDay = null, bool ShowAdvertDate = true);

public sealed record PanelListingActionsViewModel(int ProductId, bool IsAgent = false);
