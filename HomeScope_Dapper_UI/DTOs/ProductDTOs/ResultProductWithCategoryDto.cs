namespace HomeScope_Dapper_UI.DTOs.ProductDTOs
{
    public class ResultProductWithCategoryDto
    {
        public int ProductId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
    }
}
