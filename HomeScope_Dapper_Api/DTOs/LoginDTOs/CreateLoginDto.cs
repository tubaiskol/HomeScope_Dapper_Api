using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.LoginDTOs
{
    public class CreateLoginDto
    {
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
