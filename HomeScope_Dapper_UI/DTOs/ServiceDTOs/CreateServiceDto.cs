namespace HomeScope_Dapper_UI.DTOs.ServiceDTOs
{
    public class CreateServiceDto
    {
        public string ServiceName { get; set; } = string.Empty;
        public bool ServiceStatus { get; set; }
    }
}
