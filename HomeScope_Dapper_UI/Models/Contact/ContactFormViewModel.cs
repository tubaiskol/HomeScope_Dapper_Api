using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_UI.Models.Contact
{
    public sealed class ContactFormViewModel
    {
        [Required(ErrorMessage = "Enter your full name.")]
        [StringLength(100, ErrorMessage = "Name must be 100 characters or fewer.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your email address.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(150, ErrorMessage = "Email must be 150 characters or fewer.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter a subject.")]
        [StringLength(150, ErrorMessage = "Subject must be 150 characters or fewer.")]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter your message.")]
        [StringLength(2000, ErrorMessage = "Message must be 2,000 characters or fewer.")]
        public string Message { get; set; } = string.Empty;

        /// <summary>
        /// Honeypot field left empty by legitimate visitors.
        /// </summary>
        public string? Website { get; set; }

        public int? ReturnPropertyId { get; set; }
    }
}
