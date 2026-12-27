namespace HomeScope_Dapper_UI.DTOs.ProductDTOs
{
    public sealed class PagedProductSearchResultDto
    {
        public List<ResultProductDto> Items { get; set; } = [];
        public List<string> AvailableCategories { get; set; } = [];
        public List<string> AvailableCities { get; set; } = [];
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 9;
        public int TotalCount { get; set; }
        public int TotalPages { get; set; } = 1;
    }
}
