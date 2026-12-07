namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public class UpdateProductDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CoverImage { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool DealOfTheDay { get; set; }
    }
}
