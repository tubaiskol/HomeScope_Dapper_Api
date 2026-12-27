namespace HomeScope_Dapper_UI.DTOs.BottomGridDTOs
{
    public class UpdateBottomGridDto
    {
        public int BottomGridID { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ButtonText { get; set; } = string.Empty;
        public string ButtonUrl { get; set; } = string.Empty;
    }
}
