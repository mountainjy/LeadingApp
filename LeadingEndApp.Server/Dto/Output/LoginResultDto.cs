namespace LeadingEndApp.Server.Dto.Output
{
    public class LoginResultDto
    {
        public string Token { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }
}
