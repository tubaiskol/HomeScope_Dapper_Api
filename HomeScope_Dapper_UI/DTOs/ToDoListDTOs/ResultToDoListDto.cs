namespace HomeScope_Dapper_UI.DTOs.ToDoListDTOs
{
    public class ResultToDoListDto
    {
        public int ToDoListID { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool Status { get; set; }
    }
}
