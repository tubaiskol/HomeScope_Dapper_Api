namespace HomeScope_Dapper_Api.DTOs.CategoryDTOs
{
    public class UpdateCategoryDto
    {
        public string CategoryName { get; set; } = string.Empty;
        public bool CategoryStatus { get; set; } = false;
    }
}
