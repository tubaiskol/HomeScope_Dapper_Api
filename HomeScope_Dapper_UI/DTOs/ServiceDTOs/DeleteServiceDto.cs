namespace HomeScope_Dapper_UI.DTOs.ServiceDTOs
{
    public class DeleteServiceDto
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public bool ServiceStatus { get; set; }
    }
}
