namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public class ResultProductDto
    {
        public int ProductID { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string City { get; set; } 
        public string District { get; set; }
    }
}
