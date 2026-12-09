namespace HomeScope_Dapper_Api.DTOs.ProductDTOs
{
    public class ResultProductAdvertByEmployeeDto : ResultProductListItemDto
    {
        public int EmployeeId { get; set; }
        public string CategoryName { get; set; }
        public DateTime? AdvertDate { get; set; }
    }
}
