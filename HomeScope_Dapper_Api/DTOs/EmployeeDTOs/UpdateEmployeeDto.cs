namespace HomeScope_Dapper_Api.DTOs.EmployeeDTOs
{
    public class UpdateEmployeeDto
    {
        public int EmployeeId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int? UserId { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public string Mail { get; set; }
        public string PhoneNumber { get; set; }
        public string ImageUrl { get; set; }
        public bool Status { get; set; }
    }
}
