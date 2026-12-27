namespace HomeScope_Dapper_UI.DTOs.PopularLocationDTOs
{
    public class UpdatePopularLocationDto
    {
        public int LocationID { get; set; }
        public string CityName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
