namespace HomeScope_Dapper_Api.DTOs.ContactDTOs
{
    public class CreateContactDto
    {
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public DateTime SendDate { get; set; }
    }
}
