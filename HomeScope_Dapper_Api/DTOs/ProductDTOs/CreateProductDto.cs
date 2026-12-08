using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public class CreateProductDto
    {
        [Required, StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
        public decimal Price { get; set; }

        [Required, StringLength(100)]
        public string City { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string District { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Address { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Select a category.")]
        public int CategoryId { get; set; }

        [StringLength(250)]
        public string? CoverImage { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [RegularExpression("For Sale|For Rent", ErrorMessage = "Select For Sale or For Rent.")]
        public string Type { get; set; } = string.Empty;

        public bool DealOfTheDay { get; set; }
    }
}
