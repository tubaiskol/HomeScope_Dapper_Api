namespace HomeScope_Dapper_UI.DTOs.AuthDTOs
{
    public class LoginTokenDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTimeOffset ExpireDate { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
