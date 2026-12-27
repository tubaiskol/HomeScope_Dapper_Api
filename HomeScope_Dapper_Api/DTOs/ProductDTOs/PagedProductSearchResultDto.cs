namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public sealed class PagedProductSearchResultDto
    {
        public List<ResultProductWithCategoryDto> Items { get; set; } = [];
        public List<string> AvailableCategories { get; set; } = [];
        public List<string> AvailableCities { get; set; } = [];
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = ProductSearchQueryDto.DefaultPageSize;
        public int TotalCount { get; set; }
        public int TotalPages { get; set; } = 1;
    }
}
