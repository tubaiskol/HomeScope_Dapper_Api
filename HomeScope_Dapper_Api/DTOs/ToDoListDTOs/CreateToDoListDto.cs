using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.ToDoListDTOs
{
    public class CreateToDoListDto
    {
        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
