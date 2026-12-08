using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_UI.DTOs.ProductDTOs
{
    public class UpdateProductDto : CreateProductDto
    {
        [Range(1, int.MaxValue)]
        public int ProductId { get; set; }
    }
}
