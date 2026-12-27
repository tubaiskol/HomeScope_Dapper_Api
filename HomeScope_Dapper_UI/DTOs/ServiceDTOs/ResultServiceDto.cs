namespace HomeScope_Dapper_UI.DTOs.ServiceDTOs
{
    public class ResultServiceDto
    {
        public int ServiceID { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public bool ServiceStatus { get; set; }
    }
}
