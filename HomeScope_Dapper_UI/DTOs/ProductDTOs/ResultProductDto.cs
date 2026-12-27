namespace HomeScope_Dapper_UI.DTOs.ProductDTOs
{
    public class ResultProductDto
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string City { get; set; } = string.Empty;
        public string District { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CoverImage { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool DealOfTheDay { get; set; }
        public DateTime? AdvertDate { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeTitle { get; set; }
        public string? EmployeeMail { get; set; }
        public string? EmployeePhoneNumber { get; set; }
        public string? EmployeeImageUrl { get; set; }
    }
}
