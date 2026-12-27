namespace HomeScope_Dapper_UI.DTOs.EmployeeDTOs
{
    public class UpdateEmployeeDto
    {
        public int EmployeeId { get; set; }
        [System.ComponentModel.DataAnnotations.Range(1, int.MaxValue)]
        public int? UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Mail { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        [System.ComponentModel.DataAnnotations.DisplayFormat(ConvertEmptyStringToNull = false)]
        public string ImageUrl { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
