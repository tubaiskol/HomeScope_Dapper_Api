using System.ComponentModel.DataAnnotations;

namespace HomeScope_Dapper_Api.DTOs.ToDoListDTOs
{
    public class UpdateToDoListDto
    {
        [StringLength(200)]
        public string? Description { get; set; }
        public bool? Status { get; set; }
    }
}
