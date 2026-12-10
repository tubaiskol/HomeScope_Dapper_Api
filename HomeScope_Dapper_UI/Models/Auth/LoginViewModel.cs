using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_UI.Models.Auth
{
    public class LoginViewModel
    {
        [Required, StringLength(50)]
        [Display(Name = "Username")]
        public string Username { get; set; } = string.Empty;
        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public string? ReturnUrl { get; set; }
    }
}
