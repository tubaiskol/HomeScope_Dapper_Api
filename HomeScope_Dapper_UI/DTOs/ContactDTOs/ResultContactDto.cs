namespace HomeScope_Dapper_UI.DTOs.ContactDTOs
{
    public class ResultContactDto
    {
        public int ContactID { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SendDate { get; set; }
    }
}
