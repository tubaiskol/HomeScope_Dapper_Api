using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.ContactDTOs
{
    public class CreateContactDto
    {
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string Subject { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(2000)]
        public string Message { get; set; } = string.Empty;

        public DateTime SendDate { get; set; }
    }
}
