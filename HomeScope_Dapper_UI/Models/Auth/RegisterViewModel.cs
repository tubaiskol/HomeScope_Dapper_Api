using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_UI.Models.Auth
{
    public class RegisterViewModel
    {
        [Required, StringLength(50)]
        [Display(Name = "Full name")]
        public string Name { get; set; } = string.Empty;
        [Required, StringLength(50), EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Required, StringLength(50)]
        public string Username { get; set; } = string.Empty;
        [Required, StringLength(128, MinimumLength = 8), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        [Required, DataType(DataType.Password), Compare(nameof(Password), ErrorMessage = "The passwords do not match.")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
