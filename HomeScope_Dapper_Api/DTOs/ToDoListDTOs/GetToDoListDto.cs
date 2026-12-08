namespace HomeScope_Dapper_Api.DTOs.ToDoListDTOs
{
    public class GetToDoListDto
    {
        public int ToDoListID { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}
