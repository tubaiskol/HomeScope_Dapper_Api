using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.LoginDTOs
{
    public class CreateRegisterDto
    {
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;
        [Required, StringLength(128, MinimumLength = 8)]
        public string Password { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(50)]
        public string Email { get; set; } = string.Empty;
    }
}
